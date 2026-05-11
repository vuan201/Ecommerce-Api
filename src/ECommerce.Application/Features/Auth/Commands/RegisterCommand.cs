using ECommerce.Application.Features.Auth.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Auth.Commands;

public record RegisterCommand(string Email, string UserName, string Password) : IRequest<AuthResponse>;
