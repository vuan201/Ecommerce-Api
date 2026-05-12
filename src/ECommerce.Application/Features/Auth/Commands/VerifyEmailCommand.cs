using MediatR;

namespace ECommerce.Application.Features.Auth.Commands;

public record VerifyEmailCommand(Guid UserId, string Token) : IRequest;
