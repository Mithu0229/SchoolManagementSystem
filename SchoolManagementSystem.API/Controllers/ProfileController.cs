using Microsoft.AspNetCore.Authorization;
using SchoolManagementSystem.Application.GS.Users.Commands;
using SchoolManagementSystem.Application.GS.Users.Models;

namespace SchoolManagementSystem.API.Controllers;

/// <summary>
/// The logged-in user's own profile. Every action works on the user from the
/// login token, never on an id sent by the client.
/// </summary>
[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ProfileController : PublicBaseController
{
    [HttpGet("me")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(MyProfileResponse))]
    public Task<IResult> GetMyProfile() => Mediator.Send(new GetMyProfileQuery());

    [HttpPut("update-me")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(MyProfileResponse))]
    public Task<IResult> UpdateMyProfile([FromBody] UpdateMyProfileRequest request)
        => Mediator.Send(new UpdateMyProfileCommand(request));

    [HttpPost("change-password")]
    public Task<IResult> ChangeMyPassword([FromBody] ChangeMyPasswordRequest request)
        => Mediator.Send(new ChangeMyPasswordCommand(request));
}
