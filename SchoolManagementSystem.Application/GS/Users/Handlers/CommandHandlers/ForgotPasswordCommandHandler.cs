using System.Collections.Concurrent;
using System.Net;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Application.Common;
using SchoolManagementSystem.Application.GS.Users.Commands;
using SchoolManagementSystem.Domain.Entities;
using SchoolManagementSystem.Domain.Enums;

namespace SchoolManagementSystem.Application.GS.Users.Handlers.CommandHandlers;

/// <summary>
/// Anonymous "forgot password": sets a new random password and emails it to the address on file.
/// </summary>
public class ForgotPasswordCommandHandler : IHttpRequestHandler<ForgotPasswordCommand>
{
    private const int PasswordLength = 10;

    // No look-alike characters (0/O, 1/l/I): people retype this from an email.
    private const string PasswordCharacters = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789";

    // Same answer whether or not the address is known, so it cannot be used to find accounts.
    private const string SentMessage = "If an account uses this email, a new password has been sent to it.";

    private static readonly TimeSpan Cooldown = TimeSpan.FromMinutes(2);
    private static readonly ConcurrentDictionary<string, DateTime> LastRequests = new();

    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailService _emailService;

    public ForgotPasswordCommandHandler(IUnitOfWork unitOfWork, IEmailService emailService)
    {
        _unitOfWork = unitOfWork;
        _emailService = emailService;
    }

    public async Task<IResult> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        var email = request.ForgotPassword?.Email?.Trim().ToLowerInvariant();
        if (string.IsNullOrEmpty(email) || !email.Contains('@'))
            return Result.Fail<string>(StatusCodes.Status400BadRequest, "Enter a valid email address.");

        // Limits how often someone else's password can be reset and their inbox filled.
        var now = DateTime.UtcNow;
        if (LastRequests.TryGetValue(email, out var last) && now - last < Cooldown)
            return Result.Success(SentMessage);
        LastRequests[email] = now;

        try
        {
            foreach (var user in await FindAccountsAsync(email, cancellationToken))
            {
                var password = RandomNumberGenerator.GetString(PasswordCharacters, PasswordLength);

                // Send before saving: if the mail fails, the old password keeps working.
                await _emailService.SendEmailWithAttachmentAsync(
                    email, "Your new password", BuildBody(user, password), null!, null!);

                user.Password = BCrypt.Net.BCrypt.HashPassword(password);
                user.ModifiedDate = now;
                await _unitOfWork.UserRepository.UpdateAsync(user);
                await _unitOfWork.CommitAsync();
            }

            return Result.Success(SentMessage);
        }
        catch (Exception ex)
        {
            LastRequests.TryRemove(email, out _);
            Console.WriteLine($"Forgot password failed: {ex.Message}");
            return Result.Fail<string>(StatusCodes.Status500InternalServerError,
                "The email could not be sent. Please try again later.");
        }
    }

    private async Task<List<User>> FindAccountsAsync(string email, CancellationToken cancellationToken)
    {
        // Students: match the real addresses on their record. Their login name is generated from
        // their name (FullName@gmail.com) and may be a stranger's mailbox, so never mail it.
        var studentIds = await _unitOfWork.StudentInfoRepository.GetAllNoneDeleted(true, true)
            .Where(s => s.StudentEmail!.ToLower() == email
                || s.GuardianInfo!.FatherEmail!.ToLower() == email
                || s.GuardianInfo!.MotherEmail!.ToLower() == email)
            .Select(s => s.Id)
            .ToListAsync(cancellationToken);

        // Some accounts hold an admission id instead of the student id.
        var admissionIds = await _unitOfWork.AdmissionRepository.GetAllNoneDeleted(true, true)
            .Where(a => studentIds.Contains(a.StudentId))
            .Select(a => a.Id)
            .ToListAsync(cancellationToken);
        var ids = studentIds.Concat(admissionIds).ToList();

        return await _unitOfWork.UserRepository.GetAllNoneDeleted(false, true)
            .Where(u => u.IsActive
                && (u.UserType == UserTypes.Student
                    ? u.StudentId != null && ids.Contains(u.StudentId.Value)
                    : u.Email.ToLower() == email))
            .ToListAsync(cancellationToken);
    }

    private static string BuildBody(User user, string password) =>
        $"<p>Dear {WebUtility.HtmlEncode(user.FirstName)},</p>" +
        "<p>A new password was requested for your account.</p>" +
        $"<p>User name: <strong>{WebUtility.HtmlEncode(user.Email)}</strong><br/>" +
        $"New password: <strong>{password}</strong></p>" +
        "<p>Please sign in and change this password.</p>";
}
