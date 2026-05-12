using MediatR;

namespace ECommerce.Application.Features.Auth.Commands;

public record ForgotPasswordCommand(string Email) : IRequest;
