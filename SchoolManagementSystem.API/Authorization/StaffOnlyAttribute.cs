using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Application.School.Students.Models;
using SchoolManagementSystem.Domain.Enums;

namespace SchoolManagementSystem.API.Authorization;

/// <summary>
/// Refuses student accounts. Actions marked <see cref="AllowAnonymousAttribute"/> are skipped, and actions
/// marked <see cref="StudentSelfAttribute"/> also accept a student asking for their own record.
/// The user type is read from the database, so tokens issued earlier are covered too.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class StaffOnlyAttribute : Attribute, IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var metadata = context.ActionDescriptor.EndpointMetadata;
        if (metadata.OfType<IAllowAnonymous>().Any())
        {
            await next();
            return;
        }

        var services = context.HttpContext.RequestServices;
        var userId = services.GetRequiredService<ICurrentUserService>().UserId;
        var unitOfWork = services.GetRequiredService<IUnitOfWork>();

        var user = await unitOfWork.UserRepository.GetAllNoneDeleted(true, true)
            .Where(x => x.Id == userId && x.IsActive)
            .Select(x => new { x.UserType, x.StudentId })
            .FirstOrDefaultAsync(context.HttpContext.RequestAborted);

        var allowed = user != null && user.UserType != UserTypes.Student;

        var self = metadata.OfType<StudentSelfAttribute>().FirstOrDefault();
        if (!allowed && self != null && user?.StudentId != null
            && context.ActionArguments.TryGetValue(self.Argument, out var argument))
        {
            var requested = argument switch
            {
                Guid id => id,
                StudentInfoUpdateRequest request => request.Id,
                _ => Guid.Empty
            };

            // Some accounts hold an admission id instead of the student id (login resolves both).
            allowed = requested != Guid.Empty
                && (requested == user.StudentId
                    || await unitOfWork.AdmissionRepository.GetAllNoneDeleted(true, true)
                        .AnyAsync(x => x.Id == user.StudentId && x.StudentId == requested, context.HttpContext.RequestAborted));
        }

        if (!allowed)
        {
            context.Result = new ForbidResult();
            return;
        }

        await next();
    }
}

/// <summary>Lets a student call a <see cref="StaffOnlyAttribute"/> action for their own student id.</summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class StudentSelfAttribute(string argument) : Attribute
{
    /// <summary>Name of the action parameter that carries the student id.</summary>
    public string Argument { get; } = argument;
}
