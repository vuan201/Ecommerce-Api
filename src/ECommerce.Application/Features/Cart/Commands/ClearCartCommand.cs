using MediatR;

namespace ECommerce.Application.Features.Cart.Commands;

public record ClearCartCommand(Guid UserId) : IRequest;
