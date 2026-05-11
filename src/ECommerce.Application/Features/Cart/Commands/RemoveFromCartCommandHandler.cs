using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces.Repositories;
using MediatR;

namespace ECommerce.Application.Features.Cart.Commands;

public class RemoveFromCartCommandHandler : IRequestHandler<RemoveFromCartCommand>
{
    private readonly ICartRepository _cartRepository;

    public RemoveFromCartCommandHandler(ICartRepository cartRepository) => _cartRepository = cartRepository;

    public async Task Handle(RemoveFromCartCommand request, CancellationToken ct)
    {
        var cart = await _cartRepository.GetCartAsync(request.UserId, ct)
            ?? throw new NotFoundException("Cart", request.UserId);

        cart.RemoveItem(request.ProductId, request.VariantId);
        await _cartRepository.SaveCartAsync(cart, ct);
    }
}
