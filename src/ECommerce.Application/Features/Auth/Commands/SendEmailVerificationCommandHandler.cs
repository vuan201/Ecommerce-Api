using ECommerce.Domain.Entities.Identity;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces.Services;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace ECommerce.Application.Features.Auth.Commands;

public class SendEmailVerificationCommandHandler : IRequestHandler<SendEmailVerificationCommand>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IEmailService _emailService;
    private readonly IConfiguration _config;

    public SendEmailVerificationCommandHandler(
        UserManager<ApplicationUser> userManager,
        IEmailService emailService,
        IConfiguration config)
    {
        _userManager = userManager;
        _emailService = emailService;
        _config = config;
    }

    public async Task Handle(SendEmailVerificationCommand request, CancellationToken ct)
    {
        var user = await _userManager.FindByIdAsync(request.UserId.ToString())
            ?? throw new NotFoundException(nameof(ApplicationUser), request.UserId);

        if (user.EmailConfirmed)
            throw new DomainException("Email is already verified.");

        var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        var baseUrl = _config["AppSettings:ClientBaseUrl"] ?? "http://localhost:3000";
        var verificationLink = $"{baseUrl}/verify-email?userId={user.Id}&token={Uri.EscapeDataString(token)}";

        await _emailService.SendEmailVerificationAsync(user.Email!, verificationLink, ct);
    }
}
