using SchoolManagementSystem.Application.GS.Users.Models;

namespace SchoolManagementSystem.Application.GS.Users.Commands;

/// <summary>Get the logged-in user's profile (user comes from the token).</summary>
public record GetMyProfileQuery : IHttpRequest;

/// <summary>Update the logged-in user's own name, phone and address.</summary>
public record UpdateMyProfileCommand(UpdateMyProfileRequest Profile) : IHttpRequest;

/// <summary>Change the logged-in user's password after verifying the current one.</summary>
public record ChangeMyPasswordCommand(ChangeMyPasswordRequest Password) : IHttpRequest;
