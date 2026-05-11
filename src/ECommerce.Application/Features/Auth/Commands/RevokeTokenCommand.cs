using MediatR;

namespace ECommerce.Application.Features.Auth.Commands;

public record RevokeTokenCommand(string RefreshToken, string IpAddress) : IRequest;
