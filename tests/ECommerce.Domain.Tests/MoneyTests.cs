using ECommerce.Domain.Exceptions;
using ECommerce.Domain.ValueObjects;
using FluentAssertions;

namespace ECommerce.Domain.Tests;

public class MoneyTests
{
    [Fact]
    public void Constructor_ValidAmount_CreatesCorrectly()
    {
        var money = new Money(100_000, "VND");

        money.Amount.Should().Be(100_000);
        money.Currency.Should().Be("VND");
    }

    [Fact]
    public void Constructor_NegativeAmount_ThrowsDomainException()
    {
        var act = () => new Money(-1, "VND");

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Constructor_NormalizesCurrencyToUpperCase()
    {
        var money = new Money(1000, "vnd");

        money.Currency.Should().Be("VND");
    }

    [Fact]
    public void Zero_ReturnsZeroAmountWithCurrency()
    {
        var money = Money.Zero("USD");

        money.Amount.Should().Be(0);
        money.Currency.Should().Be("USD");
    }

    [Fact]
    public void Add_SameCurrency_ReturnsSumCorrectly()
    {
        var a = new Money(100_000, "VND");
        var b = new Money(50_000, "VND");

        var result = a + b;

        result.Amount.Should().Be(150_000);
        result.Currency.Should().Be("VND");
    }

    [Fact]
    public void Add_DifferentCurrencies_ThrowsDomainException()
    {
        var a = new Money(100, "VND");
        var b = new Money(100, "USD");

        var act = () => a + b;

        act.Should().Throw<DomainException>().WithMessage("*different currencies*");
    }

    [Fact]
    public void Subtract_SameCurrency_ReturnsDifferenceCorrectly()
    {
        var a = new Money(100_000, "VND");
        var b = new Money(30_000, "VND");

        var result = a - b;

        result.Amount.Should().Be(70_000);
        result.Currency.Should().Be("VND");
    }

    [Fact]
    public void Subtract_ResultNegative_ThrowsDomainException()
    {
        var a = new Money(30_000, "VND");
        var b = new Money(100_000, "VND");

        var act = () => a - b;

        act.Should().Throw<DomainException>().WithMessage("*negative*");
    }

    [Fact]
    public void Subtract_DifferentCurrencies_ThrowsDomainException()
    {
        var a = new Money(100, "VND");
        var b = new Money(50, "USD");

        var act = () => a - b;

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Multiply_ByInt_ReturnsCorrectAmount()
    {
        var money = new Money(50_000, "VND");

        var result = money * 3;

        result.Amount.Should().Be(150_000);
        result.Currency.Should().Be("VND");
    }

    [Fact]
    public void Multiply_ByDecimal_ReturnsCorrectAmount()
    {
        var money = new Money(100_000, "VND");

        var result = money * 0.1m;

        result.Amount.Should().Be(10_000);
    }

    [Fact]
    public void Equality_SameAmountAndCurrency_AreEqual()
    {
        var a = new Money(100_000, "VND");
        var b = new Money(100_000, "VND");

        a.Should().Be(b);
    }

    [Fact]
    public void Equality_DifferentAmount_AreNotEqual()
    {
        var a = new Money(100_000, "VND");
        var b = new Money(200_000, "VND");

        a.Should().NotBe(b);
    }

    [Fact]
    public void Equality_DifferentCurrency_AreNotEqual()
    {
        var a = new Money(100, "VND");
        var b = new Money(100, "USD");

        a.Should().NotBe(b);
    }
}
