using MediatR;

namespace ECommerce.Application.Features.Admin.Users.Commands;

public record AssignRoleCommand(Guid UserId, string Role) : IRequest;
