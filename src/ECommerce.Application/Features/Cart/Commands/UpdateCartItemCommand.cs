using MediatR;

namespace ECommerce.Application.Features.Cart.Commands;

public record UpdateCartItemCommand(
    Guid UserId,
    Guid ProductId,
    Guid? VariantId,
    int Quantity
) : IRequest;
