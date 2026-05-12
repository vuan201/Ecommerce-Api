using MediatR;

namespace ECommerce.Application.Features.Admin.Users.Commands;

public record BanUserCommand(Guid UserId) : IRequest;
