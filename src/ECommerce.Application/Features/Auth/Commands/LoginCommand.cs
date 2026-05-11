using ECommerce.Application.Features.Auth.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Auth.Commands;

public record LoginCommand(string Email, string Password, string IpAddress) : IRequest<AuthResponse>;
