using ECommerce.Domain.ValueObjects;

namespace ECommerce.Domain.Entities.Cart;

public class CartItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProductId { get; set; }
    public Guid? VariantId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? VariantName { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public Money UnitPrice { get; set; } = null!;
    public int Quantity { get; set; }
    public string Slug { get; set; } = string.Empty;

    public Money LineTotal => UnitPrice * Quantity;

    public void UpdateQuantity(int quantity) => Quantity = quantity;
}
