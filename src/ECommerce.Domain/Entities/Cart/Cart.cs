using ECommerce.Domain.ValueObjects;

namespace ECommerce.Domain.Entities.Cart;

public class Cart
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public List<CartItem> Items { get; set; } = new();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public void AddItem(CartItem newItem)
    {
        var existing = Items.FirstOrDefault(i =>
            i.ProductId == newItem.ProductId && i.VariantId == newItem.VariantId);

        if (existing is not null)
            existing.UpdateQuantity(existing.Quantity + newItem.Quantity);
        else
            Items.Add(newItem);

        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateItemQuantity(Guid productId, Guid? variantId, int quantity)
    {
        var item = Items.FirstOrDefault(i => i.ProductId == productId && i.VariantId == variantId);
        if (item is null) return;

        if (quantity <= 0)
            Items.Remove(item);
        else
            item.UpdateQuantity(quantity);

        UpdatedAt = DateTime.UtcNow;
    }

    public void RemoveItem(Guid productId, Guid? variantId)
    {
        var item = Items.FirstOrDefault(i => i.ProductId == productId && i.VariantId == variantId);
        if (item is not null)
        {
            Items.Remove(item);
            UpdatedAt = DateTime.UtcNow;
        }
    }

    public void Clear()
    {
        Items.Clear();
        UpdatedAt = DateTime.UtcNow;
    }

    public Money CalculateTotal()
    {
        if (!Items.Any()) return Money.Zero();
        return Items.Aggregate(Money.Zero(), (sum, item) => sum + item.LineTotal);
    }

    public int TotalItemCount => Items.Sum(i => i.Quantity);
}
