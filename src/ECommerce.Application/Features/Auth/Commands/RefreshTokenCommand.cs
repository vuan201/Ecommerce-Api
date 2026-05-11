using ECommerce.Application.Features.Auth.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Auth.Commands;

public record RefreshTokenCommand(string AccessToken, string RefreshToken, string IpAddress) : IRequest<AuthResponse>;
