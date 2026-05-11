using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Features.Users.Commands;
using ECommerce.Application.Features.Users.DTOs;
using ECommerce.Application.Features.Users.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Authorize]
public class UsersController : BaseApiController
{
    private readonly ICurrentUserService _currentUser;

    public UsersController(ICurrentUserService currentUser)
    {
        _currentUser = currentUser;
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetProfile(CancellationToken ct)
    {
        var userId = _currentUser.UserId ?? throw new UnauthorizedAccessException();
        var result = await Sender.Send(new GetUserProfileQuery(userId), ct);
        return OkResult(result);
    }

    [HttpPut("me")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request, CancellationToken ct)
    {
        var userId = _currentUser.UserId ?? throw new UnauthorizedAccessException();
        var command = new UpdateProfileCommand(userId, request.FirstName, request.LastName, request.DateOfBirth, request.Bio);
        var result = await Sender.Send(command, ct);
        return OkResult(result);
    }

    [HttpPost("me/avatar")]
    public async Task<IActionResult> UploadAvatar(IFormFile file, CancellationToken ct)
    {
        var userId = _currentUser.UserId ?? throw new UnauthorizedAccessException();
        var command = new UploadAvatarCommand(userId, file.OpenReadStream(), file.FileName);
        var avatarUrl = await Sender.Send(command, ct);
        return OkResult(avatarUrl, "Avatar updated.");
    }
}
