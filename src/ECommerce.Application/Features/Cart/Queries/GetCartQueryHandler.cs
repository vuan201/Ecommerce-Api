using ECommerce.Application.Features.Cart.DTOs;
using ECommerce.Domain.Interfaces.Repositories;
using MediatR;

namespace ECommerce.Application.Features.Cart.Queries;

public class GetCartQueryHandler : IRequestHandler<GetCartQuery, CartDto>
{
    private readonly ICartRepository _cartRepository;

    public GetCartQueryHandler(ICartRepository cartRepository) => _cartRepository = cartRepository;

    public async Task<CartDto> Handle(GetCartQuery request, CancellationToken ct)
    {
        var cart = await _cartRepository.GetCartAsync(request.UserId, ct);

        if (cart is null)
            return new CartDto { UserId = request.UserId };

        var total = cart.CalculateTotal();

        return new CartDto
        {
            UserId = cart.UserId,
            Items = cart.Items.Select(i => new CartItemDto
            {
                ProductId   = i.ProductId,
                VariantId   = i.VariantId,
                ProductName = i.ProductName,
                VariantName = i.VariantName,
                ImageUrl    = i.ImageUrl,
                UnitPrice   = i.UnitPrice.Amount,
                Currency    = i.UnitPrice.Currency,
                Quantity    = i.Quantity,
                LineTotal   = i.LineTotal.Amount
            }).ToList(),
            TotalAmount    = total.Amount,
            Currency       = total.Currency,
            TotalItemCount = cart.TotalItemCount,
            UpdatedAt      = cart.UpdatedAt
        };
    }
}
