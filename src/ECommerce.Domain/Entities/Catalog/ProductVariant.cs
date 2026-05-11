using ECommerce.Domain.Common;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.ValueObjects;

namespace ECommerce.Domain.Entities.Catalog;

public class ProductVariant : AuditableEntity
{
    public Guid ProductId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string SKU { get; private set; } = string.Empty;
    public Money Price { get; private set; } = null!;
    public int StockQuantity { get; private set; }

    public Product Product { get; private set; } = null!;

    public static ProductVariant Create(Guid productId, string name, string sku, Money price, int stock)
    {
        if (stock < 0) throw new DomainException("Stock quantity cannot be negative.");
        return new ProductVariant
        {
            ProductId = productId,
            Name = name,
            SKU = sku,
            Price = price,
            StockQuantity = stock
        };
    }

    public void DecrementStock(int quantity)
    {
        if (StockQuantity < quantity)
            throw new BusinessRuleViolationException("InsufficientVariantStock",
                $"Insufficient stock for variant '{Name}'.");
        StockQuantity -= quantity;
    }
}
