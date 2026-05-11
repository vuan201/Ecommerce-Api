using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces.Repositories;
using MediatR;

namespace ECommerce.Application.Features.Cart.Commands;

public class UpdateCartItemCommandHandler : IRequestHandler<UpdateCartItemCommand>
{
    private readonly ICartRepository _cartRepository;

    public UpdateCartItemCommandHandler(ICartRepository cartRepository) => _cartRepository = cartRepository;

    public async Task Handle(UpdateCartItemCommand request, CancellationToken ct)
    {
        var cart = await _cartRepository.GetCartAsync(request.UserId, ct)
            ?? throw new NotFoundException("Cart", request.UserId);

        cart.UpdateItemQuantity(request.ProductId, request.VariantId, request.Quantity);
        await _cartRepository.SaveCartAsync(cart, ct);
    }
}
