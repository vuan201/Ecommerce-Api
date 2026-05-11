namespace ECommerce.Application.Features.Orders.DTOs;

public class PlaceOrderRequest
{
    public Guid ShippingAddressId { get; set; }
    public string? CouponCode { get; set; }
    public string? Notes { get; set; }
}
