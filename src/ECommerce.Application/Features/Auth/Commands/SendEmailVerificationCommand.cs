using MediatR;

namespace ECommerce.Application.Features.Auth.Commands;

public record SendEmailVerificationCommand(Guid UserId) : IRequest;
