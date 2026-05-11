namespace ECommerce.Application.Features.Cart.DTOs;

public class AddToCartRequest
{
    public Guid ProductId { get; set; }
    public Guid? VariantId { get; set; }
    public int Quantity { get; set; } = 1;
}
