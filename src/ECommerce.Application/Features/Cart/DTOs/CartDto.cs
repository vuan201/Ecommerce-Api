namespace ECommerce.Application.Features.Cart.DTOs;

public class CartDto
{
    public Guid UserId { get; set; }
    public List<CartItemDto> Items { get; set; } = [];
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "VND";
    public int TotalItemCount { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class CartItemDto
{
    public Guid ProductId { get; set; }
    public Guid? VariantId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? VariantName { get; set; }
    public string? ImageUrl { get; set; }
    public decimal UnitPrice { get; set; }
    public string Currency { get; set; } = "VND";
    public int Quantity { get; set; }
    public decimal LineTotal { get; set; }
}
