using ECommerce.Domain.Common;
using ECommerce.Domain.Entities.Orders;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.ValueObjects;

namespace ECommerce.Domain.Entities.Payments;

public class Payment : AuditableEntity
{
    public Guid OrderId { get; private set; }
    public PaymentMethod Method { get; private set; }
    public PaymentStatus Status { get; private set; } = PaymentStatus.Pending;
    public Money Amount { get; private set; } = null!;
    public string? TransactionId { get; private set; }
    public string? GatewayResponse { get; private set; }
    public DateTime? PaidAt { get; private set; }

    public Order Order { get; private set; } = null!;

    public static Payment Create(Guid orderId, PaymentMethod method, Money amount)
    {
        return new Payment
        {
            OrderId = orderId,
            Method = method,
            Amount = amount,
            Status = PaymentStatus.Pending
        };
    }

    public void MarkPaid(string transactionId, string? gatewayResponse = null)
    {
        if (Status != PaymentStatus.Pending && Status != PaymentStatus.Authorized)
            throw new BusinessRuleViolationException("InvalidPaymentTransition",
                $"Cannot mark payment as paid from status '{Status}'.");
        Status = PaymentStatus.Captured;
        TransactionId = transactionId;
        GatewayResponse = gatewayResponse;
        PaidAt = DateTime.UtcNow;
    }

    public void MarkFailed(string? gatewayResponse = null)
    {
        Status = PaymentStatus.Failed;
        GatewayResponse = gatewayResponse;
    }

    public void MarkRefunded()
    {
        if (Status != PaymentStatus.Captured)
            throw new BusinessRuleViolationException("InvalidRefund", "Only captured payments can be refunded.");
        Status = PaymentStatus.Refunded;
    }
}
