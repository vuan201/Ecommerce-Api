using ECommerce.Domain.Entities.Cart;
using ECommerce.Domain.Entities.Orders;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.ValueObjects;
using FluentAssertions;
using CartAggregate = ECommerce.Domain.Entities.Cart.Cart;

namespace ECommerce.Domain.Tests;

public class OrderTests
{
    private static CartAggregate BuildCartWithItems(int quantity = 2)
    {
        var cart = new CartAggregate { UserId = Guid.NewGuid() };
        cart.AddItem(new CartItem
        {
            ProductId = Guid.NewGuid(),
            ProductName = "Áo thun",
            UnitPrice = new Money(150_000, "VND"),
            Quantity = quantity,
            Slug = "ao-thun",
            ImageUrl = "https://example.com/img.jpg"
        });
        return cart;
    }

    [Fact]
    public void CreateFromCart_EmptyCart_ThrowsBusinessRuleViolationException()
    {
        var emptyCart = new CartAggregate { UserId = Guid.NewGuid() };

        var act = () => Order.CreateFromCart(
            emptyCart, Guid.NewGuid(), Guid.NewGuid(),
            new Money(30_000, "VND"), Money.Zero("VND"));

        act.Should().Throw<BusinessRuleViolationException>().WithMessage("*empty cart*");
    }

    [Fact]
    public void CreateFromCart_WithItems_CreatesOrderWithCorrectTotals()
    {
        var cart = BuildCartWithItems(quantity: 2);
        var shippingCost = new Money(30_000, "VND");
        var discount = Money.Zero("VND");

        var order = Order.CreateFromCart(cart, Guid.NewGuid(), Guid.NewGuid(), shippingCost, discount);

        // SubTotal = 150_000 * 2 = 300_000
        order.SubTotal.Amount.Should().Be(300_000);
        // Total = 300_000 + 30_000 - 0 = 330_000
        order.Total.Amount.Should().Be(330_000);
        order.Status.Should().Be(OrderStatus.Pending);
        order.Items.Should().HaveCount(1);
        order.OrderNumber.Should().StartWith("ORD-");
    }

    [Fact]
    public void CreateFromCart_WithDiscount_ReducesTotalCorrectly()
    {
        var cart = BuildCartWithItems(quantity: 1);
        var shippingCost = new Money(30_000, "VND");
        var discount = new Money(50_000, "VND");

        var order = Order.CreateFromCart(cart, Guid.NewGuid(), Guid.NewGuid(), shippingCost, discount, "SALE10");

        // Total = 150_000 + 30_000 - 50_000 = 130_000
        order.Total.Amount.Should().Be(130_000);
        order.CouponCode.Should().Be("SALE10");
    }

    [Fact]
    public void UpdateStatus_ValidTransition_ChangesStatus()
    {
        var order = Order.CreateFromCart(
            BuildCartWithItems(), Guid.NewGuid(), Guid.NewGuid(),
            new Money(30_000, "VND"), Money.Zero("VND"));

        order.UpdateStatus(OrderStatus.Confirmed);

        order.Status.Should().Be(OrderStatus.Confirmed);
    }

    [Fact]
    public void UpdateStatus_InvalidTransition_ThrowsBusinessRuleViolationException()
    {
        var order = Order.CreateFromCart(
            BuildCartWithItems(), Guid.NewGuid(), Guid.NewGuid(),
            new Money(30_000, "VND"), Money.Zero("VND"));

        // Pending → Delivered is not allowed
        var act = () => order.UpdateStatus(OrderStatus.Delivered);

        act.Should().Throw<BusinessRuleViolationException>().WithMessage("*transition*");
    }

    [Fact]
    public void Cancel_FromPending_SucceedsAndSetsCancellationReason()
    {
        var order = Order.CreateFromCart(
            BuildCartWithItems(), Guid.NewGuid(), Guid.NewGuid(),
            new Money(30_000, "VND"), Money.Zero("VND"));

        order.Cancel("Customer changed mind");

        order.Status.Should().Be(OrderStatus.Cancelled);
        order.CancellationReason.Should().Be("Customer changed mind");
    }

    [Fact]
    public void Cancel_FromDelivered_ThrowsBusinessRuleViolationException()
    {
        var order = Order.CreateFromCart(
            BuildCartWithItems(), Guid.NewGuid(), Guid.NewGuid(),
            new Money(30_000, "VND"), Money.Zero("VND"));
        order.UpdateStatus(OrderStatus.Confirmed);
        order.UpdateStatus(OrderStatus.Processing);
        order.UpdateStatus(OrderStatus.Shipped);
        order.UpdateStatus(OrderStatus.Delivered);

        var act = () => order.Cancel("Too late");

        act.Should().Throw<BusinessRuleViolationException>();
    }

    [Fact]
    public void UpdateStatus_AllowedTransitionChain_WorksCorrectly()
    {
        var order = Order.CreateFromCart(
            BuildCartWithItems(), Guid.NewGuid(), Guid.NewGuid(),
            new Money(30_000, "VND"), Money.Zero("VND"));

        order.UpdateStatus(OrderStatus.Confirmed);
        order.UpdateStatus(OrderStatus.Processing);
        order.UpdateStatus(OrderStatus.Shipped);
        order.UpdateStatus(OrderStatus.Delivered);

        order.Status.Should().Be(OrderStatus.Delivered);
    }
}
