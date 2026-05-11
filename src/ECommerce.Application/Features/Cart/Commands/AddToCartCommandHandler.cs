using ECommerce.Domain.Entities.Cart;
using ECommerce.Domain.Entities.Catalog;
using CartEntity = ECommerce.Domain.Entities.Cart.Cart;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces.Repositories;
using ECommerce.Domain.ValueObjects;
using MediatR;

namespace ECommerce.Application.Features.Cart.Commands;

public class AddToCartCommandHandler : IRequestHandler<AddToCartCommand>
{
    private readonly ICartRepository _cartRepository;
    private readonly IUnitOfWork _uow;

    public AddToCartCommandHandler(ICartRepository cartRepository, IUnitOfWork uow)
    {
        _cartRepository = cartRepository;
        _uow = uow;
    }

    public async Task Handle(AddToCartCommand request, CancellationToken ct)
    {
        var product = await _uow.Products.GetByIdAsync(request.ProductId, ct)
            ?? throw new NotFoundException(nameof(Product), request.ProductId);

        if (product.StockQuantity < request.Quantity)
            throw new BusinessRuleViolationException("InsufficientStock", "Not enough stock available.");

        Money unitPrice = product.BasePrice;
        string? variantName = null;

        if (request.VariantId.HasValue)
        {
            var variant = product.Variants.FirstOrDefault(v => v.Id == request.VariantId)
                ?? throw new NotFoundException(nameof(ProductVariant), request.VariantId.Value);
            unitPrice = variant.Price;
            variantName = variant.Name;
        }

        var cart = await _cartRepository.GetCartAsync(request.UserId, ct) ?? new CartEntity { UserId = request.UserId };
        var primaryImage = product.Images.FirstOrDefault(i => i.IsPrimary) ?? product.Images.FirstOrDefault();

        var cartItem = new CartItem
        {
            ProductId   = product.Id,
            VariantId   = request.VariantId,
            ProductName = product.Name,
            VariantName = variantName,
            ImageUrl    = primaryImage?.Url ?? string.Empty,
            Slug        = product.Slug,
            UnitPrice   = unitPrice,
            Quantity    = request.Quantity
        };

        cart.AddItem(cartItem);
        await _cartRepository.SaveCartAsync(cart, ct);
    }
}
