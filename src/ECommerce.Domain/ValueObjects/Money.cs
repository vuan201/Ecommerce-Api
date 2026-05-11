using ECommerce.Domain.Common;
using ECommerce.Domain.Exceptions;

namespace ECommerce.Domain.ValueObjects;

public sealed class Money : ValueObject
{
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = string.Empty;

    private Money() { }

    public Money(decimal amount, string currency = "VND")
    {
        if (amount < 0) throw new DomainException("Amount cannot be negative.");
        Amount = amount;
        Currency = currency.ToUpperInvariant();
    }

    public static Money Zero(string currency = "VND") => new(0, currency);

    public static Money operator +(Money a, Money b)
    {
        if (a.Currency != b.Currency)
            throw new DomainException($"Cannot add Money with different currencies: {a.Currency} and {b.Currency}.");
        return new Money(a.Amount + b.Amount, a.Currency);
    }

    public static Money operator -(Money a, Money b)
    {
        if (a.Currency != b.Currency)
            throw new DomainException($"Cannot subtract Money with different currencies: {a.Currency} and {b.Currency}.");
        if (a.Amount < b.Amount)
            throw new DomainException("Subtraction would result in a negative amount.");
        return new Money(a.Amount - b.Amount, a.Currency);
    }

    public static Money operator *(Money m, int qty) => new(m.Amount * qty, m.Currency);
    public static Money operator *(Money m, decimal factor) => new(m.Amount * factor, m.Currency);

    public override string ToString() => $"{Amount:N0} {Currency}";

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Amount;
        yield return Currency;
    }
}
