using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Features.Auth.Commands;
using ECommerce.Application.Features.Auth.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

public class AuthController(ICurrentUserService currentUser) : BaseApiController
{
    private readonly ICurrentUserService _currentUser = currentUser;

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken ct)
    {
        var command = new RegisterCommand(request.Email, request.UserName, request.Password);
        var result = await Sender.Send(command, ct);
        return OkResult(result);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var command = new LoginCommand(request.Email, request.Password, ip);
        var result = await Sender.Send(command, ct);
        return OkResult(result);
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest request, CancellationToken ct)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var command = new RefreshTokenCommand(request.AccessToken, request.RefreshToken, ip);
        var result = await Sender.Send(command, ct);
        return OkResult(result);
    }

    [HttpPost("revoke")]
    [Authorize]
    public async Task<IActionResult> Revoke([FromBody] RefreshTokenRequest request, CancellationToken ct)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var command = new RevokeTokenCommand(request.RefreshToken, ip);
        await Sender.Send(command, ct);
        return OkResult<object?>(null, "Token revoked.");
    }

    [HttpPost("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request, CancellationToken ct)
    {
        var userId = _currentUser.UserId ?? throw new UnauthorizedAccessException();
        var command = new ChangePasswordCommand(userId, request.CurrentPassword, request.NewPassword);
        await Sender.Send(command, ct);
        return OkResult<object?>(null, "Password changed successfully.");
    }

    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request, CancellationToken ct)
    {
        await Sender.Send(new ForgotPasswordCommand(request.Email), ct);
        return OkResult<object?>(null, "If the email is registered, a reset link has been sent.");
    }

    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request, CancellationToken ct)
    {
        var command = new ResetPasswordCommand(request.Email, request.Token, request.NewPassword);
        await Sender.Send(command, ct);
        return OkResult<object?>(null, "Password has been reset successfully.");
    }

    [HttpPost("send-verification")]
    [Authorize]
    public async Task<IActionResult> SendEmailVerification(CancellationToken ct)
    {
        var userId = _currentUser.UserId ?? throw new UnauthorizedAccessException();
        await Sender.Send(new SendEmailVerificationCommand(userId), ct);
        return OkResult<object?>(null, "Verification email sent.");
    }

    [HttpPost("verify-email")]
    [AllowAnonymous]
    public async Task<IActionResult> VerifyEmail([FromBody] VerifyEmailRequest request, CancellationToken ct)
    {
        var command = new VerifyEmailCommand(request.UserId, request.Token);
        await Sender.Send(command, ct);
        return OkResult<object?>(null, "Email verified successfully.");
    }
}
