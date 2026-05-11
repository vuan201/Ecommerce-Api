using ECommerce.Domain.Common;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.ValueObjects;

namespace ECommerce.Domain.Entities.Promotions;

public class Coupon : AuditableEntity
{
    public string Code { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public DiscountType DiscountType { get; private set; }
    public decimal DiscountValue { get; private set; }
    public decimal? MinimumOrderAmount { get; private set; }
    public decimal? MaximumDiscountAmount { get; private set; }
    public int? MaxUsageCount { get; private set; }
    public int UsedCount { get; private set; }
    public DateTime? StartsAt { get; private set; }
    public DateTime? ExpiresAt { get; private set; }
    public bool IsActive { get; private set; }
    public string Currency { get; private set; } = "VND";

    public bool IsValid(Money orderTotal)
    {
        if (!IsActive) return false;
        if (IsDeleted) return false;
        var now = DateTime.UtcNow;
        if (StartsAt.HasValue && now < StartsAt) return false;
        if (ExpiresAt.HasValue && now > ExpiresAt) return false;
        if (MaxUsageCount.HasValue && UsedCount >= MaxUsageCount) return false;
        if (MinimumOrderAmount.HasValue && orderTotal.Amount < MinimumOrderAmount) return false;
        return true;
    }

    public Money CalculateDiscount(Money orderTotal)
    {
        if (!IsValid(orderTotal)) return Money.Zero(orderTotal.Currency);

        decimal discount = DiscountType switch
        {
            DiscountType.Percentage => orderTotal.Amount * (DiscountValue / 100),
            DiscountType.FixedAmount => DiscountValue,
            _ => 0
        };

        if (MaximumDiscountAmount.HasValue && discount > MaximumDiscountAmount.Value)
            discount = MaximumDiscountAmount.Value;

        discount = Math.Min(discount, orderTotal.Amount);
        return new Money(discount, orderTotal.Currency);
    }

    public void IncrementUsage()
    {
        if (MaxUsageCount.HasValue && UsedCount >= MaxUsageCount)
            throw new BusinessRuleViolationException("CouponExhausted", $"Coupon '{Code}' has reached its usage limit.");
        UsedCount++;
    }

    public static Coupon Create(
        string code, DiscountType discountType, decimal discountValue,
        bool isActive = true, decimal? minOrderAmount = null,
        decimal? maxDiscount = null, int? maxUsage = null,
        DateTime? startsAt = null, DateTime? expiresAt = null,
        string? description = null, string currency = "VND")
    {
        if (discountValue <= 0) throw new DomainException("Discount value must be positive.");
        if (discountType == DiscountType.Percentage && discountValue > 100)
            throw new DomainException("Percentage discount cannot exceed 100.");

        return new Coupon
        {
            Code = code.ToUpperInvariant(),
            DiscountType = discountType,
            DiscountValue = discountValue,
            IsActive = isActive,
            MinimumOrderAmount = minOrderAmount,
            MaximumDiscountAmount = maxDiscount,
            MaxUsageCount = maxUsage,
            StartsAt = startsAt,
            ExpiresAt = expiresAt,
            Description = description,
            Currency = currency
        };
    }
}
