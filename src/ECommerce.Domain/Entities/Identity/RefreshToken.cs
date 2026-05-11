using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities.Identity;

public class RefreshToken : BaseEntity
{
    public Guid UserId { get; private set; }
    public string Token { get; private set; } = string.Empty;
    public DateTime ExpiresAt { get; private set; }
    public bool IsRevoked { get; private set; }
    public DateTime? RevokedAt { get; private set; }
    public string? ReplacedByToken { get; private set; }
    public string? CreatedByIp { get; private set; }
    public string? RevokedByIp { get; private set; }

    public ApplicationUser User { get; private set; } = null!;

    public bool IsActive => !IsRevoked && DateTime.UtcNow < ExpiresAt;

    public static RefreshToken Create(Guid userId, string token, string createdByIp, int expiryDays = 7)
    {
        return new RefreshToken
        {
            UserId = userId,
            Token = token,
            ExpiresAt = DateTime.UtcNow.AddDays(expiryDays),
            CreatedByIp = createdByIp
        };
    }

    public void Revoke(string revokedByIp, string? replacedByToken = null)
    {
        IsRevoked = true;
        RevokedAt = DateTime.UtcNow;
        RevokedByIp = revokedByIp;
        ReplacedByToken = replacedByToken;
    }
}
