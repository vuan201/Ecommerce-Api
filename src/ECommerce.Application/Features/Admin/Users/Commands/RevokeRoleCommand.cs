using MediatR;

namespace ECommerce.Application.Features.Admin.Users.Commands;

public record RevokeRoleCommand(Guid UserId, string Role) : IRequest;
