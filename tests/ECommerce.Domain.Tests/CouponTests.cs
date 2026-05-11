using ECommerce.Domain.Entities.Promotions;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.ValueObjects;
using FluentAssertions;

namespace ECommerce.Domain.Tests;

public class CouponTests
{
    private static Coupon MakePercentageCoupon(
        decimal percent = 10, bool isActive = true,
        decimal? minOrder = null, decimal? maxDiscount = null,
        int? maxUsage = null, DateTime? expiresAt = null, DateTime? startsAt = null)
        => Coupon.Create("SAVE10", DiscountType.Percentage, percent, isActive,
            minOrder, maxDiscount, maxUsage, startsAt, expiresAt);

    [Fact]
    public void Create_ValidCoupon_SetsCodeToUpperCase()
    {
        var coupon = Coupon.Create("sale10", DiscountType.Percentage, 10);

        coupon.Code.Should().Be("SALE10");
    }

    [Fact]
    public void Create_ZeroDiscountValue_ThrowsDomainException()
    {
        var act = () => Coupon.Create("X", DiscountType.Percentage, 0);

        act.Should().Throw<DomainException>().WithMessage("*positive*");
    }

    [Fact]
    public void Create_PercentageOver100_ThrowsDomainException()
    {
        var act = () => Coupon.Create("X", DiscountType.Percentage, 101);

        act.Should().Throw<DomainException>().WithMessage("*100*");
    }

    [Fact]
    public void IsValid_ActiveNoConstraints_ReturnsTrue()
    {
        var coupon = MakePercentageCoupon();
        var orderTotal = new Money(200_000, "VND");

        coupon.IsValid(orderTotal).Should().BeTrue();
    }

    [Fact]
    public void IsValid_Inactive_ReturnsFalse()
    {
        var coupon = MakePercentageCoupon(isActive: false);

        coupon.IsValid(new Money(200_000, "VND")).Should().BeFalse();
    }

    [Fact]
    public void IsValid_Expired_ReturnsFalse()
    {
        var coupon = MakePercentageCoupon(expiresAt: DateTime.UtcNow.AddMinutes(-1));

        coupon.IsValid(new Money(200_000, "VND")).Should().BeFalse();
    }

    [Fact]
    public void IsValid_NotStartedYet_ReturnsFalse()
    {
        var coupon = MakePercentageCoupon(startsAt: DateTime.UtcNow.AddDays(1));

        coupon.IsValid(new Money(200_000, "VND")).Should().BeFalse();
    }

    [Fact]
    public void IsValid_MaxUsageReached_ReturnsFalse()
    {
        var coupon = MakePercentageCoupon(maxUsage: 1);
        coupon.IncrementUsage();

        coupon.IsValid(new Money(200_000, "VND")).Should().BeFalse();
    }

    [Fact]
    public void IsValid_OrderBelowMinimum_ReturnsFalse()
    {
        var coupon = MakePercentageCoupon(minOrder: 500_000);

        coupon.IsValid(new Money(100_000, "VND")).Should().BeFalse();
    }

    [Fact]
    public void CalculateDiscount_Percentage_ReturnsCorrectAmount()
    {
        var coupon = MakePercentageCoupon(percent: 20);
        var orderTotal = new Money(300_000, "VND");

        var discount = coupon.CalculateDiscount(orderTotal);

        discount.Amount.Should().Be(60_000); // 20% of 300_000
    }

    [Fact]
    public void CalculateDiscount_FixedAmount_ReturnsFixedDiscount()
    {
        var coupon = Coupon.Create("FLAT50", DiscountType.FixedAmount, 50_000);
        var orderTotal = new Money(300_000, "VND");

        var discount = coupon.CalculateDiscount(orderTotal);

        discount.Amount.Should().Be(50_000);
    }

    [Fact]
    public void CalculateDiscount_ExceedsMaxDiscountCap_CapsAtMax()
    {
        var coupon = MakePercentageCoupon(percent: 50, maxDiscount: 30_000);
        var orderTotal = new Money(200_000, "VND");

        var discount = coupon.CalculateDiscount(orderTotal);

        // 50% of 200_000 = 100_000, but capped at 30_000
        discount.Amount.Should().Be(30_000);
    }

    [Fact]
    public void CalculateDiscount_DiscountExceedsOrderTotal_CapsAtOrderTotal()
    {
        var coupon = Coupon.Create("FLAT", DiscountType.FixedAmount, 500_000);
        var orderTotal = new Money(100_000, "VND");

        var discount = coupon.CalculateDiscount(orderTotal);

        discount.Amount.Should().Be(100_000);
    }

    [Fact]
    public void IncrementUsage_BelowLimit_IncreasesUsedCount()
    {
        var coupon = MakePercentageCoupon(maxUsage: 5);

        coupon.IncrementUsage();

        coupon.UsedCount.Should().Be(1);
    }

    [Fact]
    public void IncrementUsage_AtLimit_ThrowsBusinessRuleViolationException()
    {
        var coupon = MakePercentageCoupon(maxUsage: 1);
        coupon.IncrementUsage();

        var act = () => coupon.IncrementUsage();

        act.Should().Throw<BusinessRuleViolationException>().WithMessage("*usage limit*");
    }
}
