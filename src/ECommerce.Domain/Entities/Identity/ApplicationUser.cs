using ECommerce.Domain.Entities.Catalog;
using ECommerce.Domain.Entities.Orders;
using ECommerce.Domain.Entities.Reviews;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Domain.Entities.Identity;

public class ApplicationUser : IdentityUser<Guid>
{
    public UserProfile? Profile { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public ICollection<Address> Addresses { get; private set; } = [];
    public ICollection<Order> Orders { get; private set; } = [];
    public ICollection<Review> Reviews { get; private set; } = [];
    public ICollection<RefreshToken> RefreshTokens { get; private set; } = [];
    public ICollection<Product> Products { get; private set; } = [];

    public static ApplicationUser Create(string email, string userName)
    {
        return new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = email,
            UserName = userName,
            NormalizedEmail = email.ToUpperInvariant(),
            NormalizedUserName = userName.ToUpperInvariant(),
            CreatedAt = DateTime.UtcNow
        };
    }

    public void SoftDelete() => IsDeleted = true;
}
