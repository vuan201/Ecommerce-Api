using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities.Identity;

public class Address : AuditableEntity
{
    public Guid UserId { get; private set; }
    public string RecipientName { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;
    public string Line1 { get; private set; } = string.Empty;
    public string? Line2 { get; private set; }
    public string Ward { get; private set; } = string.Empty;
    public string District { get; private set; } = string.Empty;
    public string Province { get; private set; } = string.Empty;
    public string Country { get; private set; } = "Vietnam";
    public bool IsDefault { get; private set; }

    public ApplicationUser User { get; private set; } = null!;

    public static Address Create(
        Guid userId, string recipientName, string phone,
        string line1, string ward, string district, string province,
        string? line2 = null, bool isDefault = false)
    {
        return new Address
        {
            UserId = userId,
            RecipientName = recipientName,
            Phone = phone,
            Line1 = line1,
            Line2 = line2,
            Ward = ward,
            District = district,
            Province = province,
            IsDefault = isDefault
        };
    }

    public void SetDefault(bool isDefault) => IsDefault = isDefault;
}
