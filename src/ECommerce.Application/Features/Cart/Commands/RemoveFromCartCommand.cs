using MediatR;

namespace ECommerce.Application.Features.Cart.Commands;

public record RemoveFromCartCommand(
    Guid UserId,
    Guid ProductId,
    Guid? VariantId
) : IRequest;
