using ECommerce.Domain.Common;
using ECommerce.Domain.Entities.Identity;
using ECommerce.Domain.Entities.Payments;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.ValueObjects;
using CartAggregate = ECommerce.Domain.Entities.Cart.Cart;

namespace ECommerce.Domain.Entities.Orders;

public class Order : AuditableEntity
{
    public string OrderNumber { get; private set; } = string.Empty;
    public Guid BuyerId { get; private set; }
    public Guid ShippingAddressId { get; private set; }
    public OrderStatus Status { get; private set; } = OrderStatus.Pending;
    public Money SubTotal { get; private set; } = null!;
    public Money ShippingCost { get; private set; } = null!;
    public Money DiscountAmount { get; private set; } = null!;
    public Money Total { get; private set; } = null!;
    public string? CouponCode { get; private set; }
    public string? Notes { get; private set; }
    public string? CancellationReason { get; private set; }

    public ApplicationUser Buyer { get; private set; } = null!;
    public Address ShippingAddress { get; private set; } = null!;
    public ICollection<OrderItem> Items { get; private set; } = new List<OrderItem>();
    public Payment? Payment { get; private set; }

    private static readonly Dictionary<OrderStatus, IReadOnlyList<OrderStatus>> AllowedTransitions = new()
    {
        [OrderStatus.Pending]    = new[] { OrderStatus.Confirmed, OrderStatus.Cancelled },
        [OrderStatus.Confirmed]  = new[] { OrderStatus.Processing, OrderStatus.Cancelled },
        [OrderStatus.Processing] = new[] { OrderStatus.Shipped, OrderStatus.Cancelled },
        [OrderStatus.Shipped]    = new[] { OrderStatus.Delivered, OrderStatus.Disputed },
        [OrderStatus.Delivered]  = new[] { OrderStatus.Refunded },
        [OrderStatus.Disputed]   = new[] { OrderStatus.Refunded, OrderStatus.Delivered },
        [OrderStatus.Cancelled]  = Array.Empty<OrderStatus>(),
        [OrderStatus.Refunded]   = Array.Empty<OrderStatus>()
    };

    public static Order CreateFromCart(CartAggregate cart, Guid buyerId, Guid shippingAddressId,
        Money shippingCost, Money discountAmount, string? couponCode = null)
    {
        if (!cart.Items.Any())
            throw new BusinessRuleViolationException("EmptyCart", "Cannot create order from an empty cart.");

        var subTotal = cart.CalculateTotal();
        var total = subTotal + shippingCost - discountAmount;

        var order = new Order
        {
            OrderNumber = GenerateOrderNumber(),
            BuyerId = buyerId,
            ShippingAddressId = shippingAddressId,
            SubTotal = subTotal,
            ShippingCost = new Money(shippingCost.Amount, shippingCost.Currency),
            DiscountAmount = new Money(discountAmount.Amount, discountAmount.Currency),
            Total = total,
            CouponCode = couponCode,
            Status = OrderStatus.Pending
        };

        foreach (var item in cart.Items)
        {
            order.Items.Add(OrderItem.Create(
                order.Id, item.ProductId, item.VariantId,
                item.ProductName, item.VariantName,
                new Money(item.UnitPrice.Amount, item.UnitPrice.Currency),
                item.Quantity));
        }

        return order;
    }

    public void UpdateStatus(OrderStatus newStatus)
    {
        if (!AllowedTransitions.TryGetValue(Status, out var allowed) || !allowed.Contains(newStatus))
            throw new BusinessRuleViolationException("InvalidStatusTransition",
                $"Cannot transition order from '{Status}' to '{newStatus}'.");
        Status = newStatus;
    }

    public void Cancel(string reason)
    {
        UpdateStatus(OrderStatus.Cancelled);
        CancellationReason = reason;
    }

    public void AddNote(string note) => Notes = note;

    private static string GenerateOrderNumber() =>
        $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";
}
