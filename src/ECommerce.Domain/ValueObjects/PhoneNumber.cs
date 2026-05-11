using System.Text.RegularExpressions;
using ECommerce.Domain.Common;
using ECommerce.Domain.Exceptions;

namespace ECommerce.Domain.ValueObjects;

public sealed class PhoneNumber : ValueObject
{
    private static readonly Regex PhoneRegex = new(@"^\+?[1-9]\d{6,14}$", RegexOptions.Compiled);

    public string Value { get; }

    public PhoneNumber(string value)
    {
        var normalized = value?.Trim() ?? "";
        if (!PhoneRegex.IsMatch(normalized))
            throw new DomainException($"'{value}' is not a valid phone number.");
        Value = normalized;
    }

    public override string ToString() => Value;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}
