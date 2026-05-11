namespace ECommerce.Application.Features.Coupons.DTOs;

public class ValidateCouponRequest
{
    public string Code { get; set; } = string.Empty;
    public decimal OrderTotal { get; set; }
    public string Currency { get; set; } = "VND";
}
