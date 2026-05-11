using MediatR;

namespace ECommerce.Application.Features.Cart.Commands;

public record AddToCartCommand(
    Guid UserId,
    Guid ProductId,
    Guid? VariantId,
    int Quantity
) : IRequest;
