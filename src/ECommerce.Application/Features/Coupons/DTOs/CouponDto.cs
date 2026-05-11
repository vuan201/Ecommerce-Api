using ECommerce.Domain.Enums;

namespace ECommerce.Application.Features.Coupons.DTOs;

public class CouponDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DiscountType DiscountType { get; set; }
    public decimal DiscountValue { get; set; }
    public decimal? MinimumOrderAmount { get; set; }
    public decimal? MaximumDiscountAmount { get; set; }
    public int? MaxUsageCount { get; set; }
    public int UsedCount { get; set; }
    public DateTime? StartsAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public bool IsActive { get; set; }
    public string Currency { get; set; } = "VND";
}

public class ValidateCouponResponse
{
    public bool IsValid { get; set; }
    public decimal DiscountAmount { get; set; }
    public string Currency { get; set; } = "VND";
    public string? Message { get; set; }
}
