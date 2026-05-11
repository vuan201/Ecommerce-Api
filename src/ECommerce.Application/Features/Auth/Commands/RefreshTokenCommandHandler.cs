using ECommerce.Application.Features.Auth.DTOs;
using ECommerce.Domain.Entities.Identity;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces.Repositories;
using ECommerce.Domain.Interfaces.Services;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Application.Features.Auth.Commands;

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, AuthResponse>
{
    private readonly IJwtService _jwtService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IUnitOfWork _uow;

    public RefreshTokenCommandHandler(IJwtService jwtService, UserManager<ApplicationUser> userManager, IUnitOfWork uow)
    {
        _jwtService = jwtService;
        _userManager = userManager;
        _uow = uow;
    }

    public async Task<AuthResponse> Handle(RefreshTokenCommand request, CancellationToken ct)
    {
        var principal = _jwtService.ValidateExpiredToken(request.AccessToken)
            ?? throw new DomainException("Invalid access token.");

        var userId = _jwtService.GetUserIdFromToken(request.AccessToken)
            ?? throw new DomainException("Invalid access token claims.");

        var storedToken = await _uow.RefreshTokens.GetByTokenAsync(request.RefreshToken, ct)
            ?? throw new NotFoundException(nameof(RefreshToken), request.RefreshToken);

        if (!storedToken.IsActive)
            throw new DomainException("Refresh token is expired or revoked.");

        if (storedToken.UserId != userId)
            throw new DomainException("Token mismatch.");

        var user = await _userManager.FindByIdAsync(userId.ToString())
            ?? throw new NotFoundException(nameof(ApplicationUser), userId);

        var newRefreshTokenString = _jwtService.GenerateRefreshTokenString();
        storedToken.Revoke(request.IpAddress, newRefreshTokenString);

        var newRefreshToken = RefreshToken.Create(user.Id, newRefreshTokenString, request.IpAddress);
        await _uow.RefreshTokens.AddAsync(newRefreshToken, ct);

        var roles = await _userManager.GetRolesAsync(user);
        var newAccessToken = _jwtService.GenerateAccessToken(user, roles);

        await _uow.SaveChangesAsync(ct);

        return new AuthResponse
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshTokenString,
            ExpiresAt = DateTime.UtcNow.AddMinutes(15),
            User = new UserInfo
            {
                Id = user.Id,
                UserName = user.UserName!,
                Email = user.Email!,
                Roles = roles
            }
        };
    }
}
