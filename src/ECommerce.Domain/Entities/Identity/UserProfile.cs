using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities.Identity;

public class UserProfile : AuditableEntity
{
    public Guid UserId { get; private set; }
    public string? FirstName { get; private set; }
    public string? LastName { get; private set; }
    public string? AvatarUrl { get; private set; }
    public string? AvatarPublicId { get; private set; }
    public DateTime? DateOfBirth { get; private set; }
    public string? Bio { get; private set; }

    public ApplicationUser User { get; private set; } = null!;

    public static UserProfile Create(Guid userId) =>
        new() { UserId = userId };

    public void Update(string? firstName, string? lastName, DateTime? dateOfBirth, string? bio)
    {
        FirstName = firstName;
        LastName = lastName;
        DateOfBirth = dateOfBirth;
        Bio = bio;
    }

    public void UpdateAvatar(string url, string publicId)
    {
        AvatarUrl = url;
        AvatarPublicId = publicId;
    }

    public string FullName => $"{FirstName} {LastName}".Trim();
}
