using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Application.GS.Users.Commands;
using SchoolManagementSystem.Application.GS.Users.Models;

namespace SchoolManagementSystem.Application.GS.Users.Handlers.CommandHandlers;

public class GetMyProfileQueryHandler : IHttpRequestHandler<GetMyProfileQuery>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;

    public GetMyProfileQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
    {
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<IResult> Handle(GetMyProfileQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var userId = _currentUser.UserId;
            if (userId is null)
                return Result.Fail<MyProfileResponse>(StatusCodes.Status401Unauthorized, "Not logged in.");

            var profile = await MyProfileReader.ReadAsync(_unitOfWork, userId.Value, cancellationToken);
            if (profile is null)
                return Result.Fail<MyProfileResponse>(StatusCodes.Status404NotFound, "User not found.");

            return Result.Success(profile);
        }
        catch (Exception ex)
        {
            return Result.Fail<MyProfileResponse>(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }
}

public class UpdateMyProfileCommandHandler : IHttpRequestHandler<UpdateMyProfileCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;

    public UpdateMyProfileCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
    {
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<IResult> Handle(UpdateMyProfileCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var userId = _currentUser.UserId;
            if (userId is null)
                return Result.Fail<MyProfileResponse>(StatusCodes.Status401Unauthorized, "Not logged in.");

            var p = request.Profile;
            if (p is null || string.IsNullOrWhiteSpace(p.FirstName) || string.IsNullOrWhiteSpace(p.LastName))
                return Result.Fail<MyProfileResponse>(StatusCodes.Status400BadRequest, "First name and last name are required.");
            if (string.IsNullOrWhiteSpace(p.PhoneNumber))
                return Result.Fail<MyProfileResponse>(StatusCodes.Status400BadRequest, "Phone number is required.");

            var user = await _unitOfWork.UserRepository.GetAllNoneDeleted(false, true)
                .FirstOrDefaultAsync(u => u.Id == userId.Value, cancellationToken);
            if (user is null)
                return Result.Fail<MyProfileResponse>(StatusCodes.Status404NotFound, "User not found.");

            user.FirstName = p.FirstName.Trim();
            user.LastName = p.LastName.Trim();
            user.PhoneNumber = p.PhoneNumber.Trim();
            user.Address = string.IsNullOrWhiteSpace(p.Address) ? null : p.Address.Trim();
            user.ModifiedById = userId.Value;
            user.ModifiedDate = DateTime.UtcNow;

            await _unitOfWork.UserRepository.UpdateAsync(user);
            await _unitOfWork.CommitAsync();

            var profile = await MyProfileReader.ReadAsync(_unitOfWork, userId.Value, cancellationToken);
            return Result.Success(profile!);
        }
        catch (Exception ex)
        {
            return Result.Fail<MyProfileResponse>(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }
}

public class ChangeMyPasswordCommandHandler : IHttpRequestHandler<ChangeMyPasswordCommand>
{
    private const int MinPasswordLength = 6;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;

    public ChangeMyPasswordCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
    {
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<IResult> Handle(ChangeMyPasswordCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var userId = _currentUser.UserId;
            if (userId is null)
                return Result.Fail<string>(StatusCodes.Status401Unauthorized, "Not logged in.");

            var p = request.Password;
            if (p is null || string.IsNullOrWhiteSpace(p.CurrentPassword) || string.IsNullOrWhiteSpace(p.NewPassword))
                return Result.Fail<string>(StatusCodes.Status400BadRequest, "Current password and new password are required.");
            if (p.NewPassword.Length < MinPasswordLength)
                return Result.Fail<string>(StatusCodes.Status400BadRequest, $"New password must be at least {MinPasswordLength} characters.");
            if (p.NewPassword != p.ConfirmPassword)
                return Result.Fail<string>(StatusCodes.Status400BadRequest, "New password and confirm password do not match.");
            if (p.NewPassword == p.CurrentPassword)
                return Result.Fail<string>(StatusCodes.Status400BadRequest, "New password must be different from the current password.");

            var user = await _unitOfWork.UserRepository.GetAllNoneDeleted(false, true)
                .FirstOrDefaultAsync(u => u.Id == userId.Value, cancellationToken);
            if (user is null)
                return Result.Fail<string>(StatusCodes.Status404NotFound, "User not found.");

            if (string.IsNullOrWhiteSpace(user.Password) || !BCrypt.Net.BCrypt.Verify(p.CurrentPassword, user.Password))
                return Result.Fail<string>(StatusCodes.Status400BadRequest, "Current password is incorrect.");

            user.Password = BCrypt.Net.BCrypt.HashPassword(p.NewPassword);
            user.ModifiedById = userId.Value;
            user.ModifiedDate = DateTime.UtcNow;

            await _unitOfWork.UserRepository.UpdateAsync(user);
            await _unitOfWork.CommitAsync();

            return Result.Success("Password changed successfully.");
        }
        catch (Exception ex)
        {
            return Result.Fail<string>(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }
}

internal static class MyProfileReader
{
    public static async Task<MyProfileResponse?> ReadAsync(IUnitOfWork unitOfWork, Guid userId, CancellationToken cancellationToken)
    {
        var user = await unitOfWork.UserRepository.GetAllNoneDeleted(true, true)
            .Where(u => u.Id == userId)
            .Select(u => new
            {
                u.Id,
                u.FirstName,
                u.LastName,
                u.Email,
                u.PhoneNumber,
                u.Address,
                u.UserType,
                u.IsActive,
                u.CreatedDate,
                u.ModifiedDate,
                TenantName = u.Tenant != null ? u.Tenant.TenantName : null
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (user is null) return null;

        var roles = await unitOfWork.UserRoleRepository.GetAllNoneDeleted(true, true)
            .Where(r => r.UserId == userId && r.Role != null)
            .Select(r => r.Role.RoleName)
            .Distinct()
            .ToListAsync(cancellationToken);

        return new MyProfileResponse
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            FullName = $"{user.FirstName} {user.LastName}".Trim(),
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            Address = user.Address,
            UserTypeName = user.UserType.ToString(),
            IsActive = user.IsActive,
            TenantName = user.TenantName,
            Roles = roles,
            CreatedDate = user.CreatedDate,
            ModifiedDate = user.ModifiedDate
        };
    }
}
