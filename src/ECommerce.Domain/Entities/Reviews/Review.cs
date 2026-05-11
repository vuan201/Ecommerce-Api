using ECommerce.Domain.Common;
using ECommerce.Domain.Entities.Catalog;
using ECommerce.Domain.Entities.Identity;
using ECommerce.Domain.Exceptions;

namespace ECommerce.Domain.Entities.Reviews;

public class Review : AuditableEntity
{
    public Guid ProductId { get; private set; }
    public Guid UserId { get; private set; }
    public int Rating { get; private set; }
    public string? Title { get; private set; }
    public string? Body { get; private set; }
    public bool IsVerifiedPurchase { get; private set; }

    public Product Product { get; private set; } = null!;
    public ApplicationUser User { get; private set; } = null!;

    public static Review Create(Guid productId, Guid userId, int rating, string? title, string? body, bool isVerifiedPurchase = false)
    {
        if (rating < 1 || rating > 5)
            throw new DomainException("Rating must be between 1 and 5.");

        return new Review
        {
            ProductId = productId,
            UserId = userId,
            Rating = rating,
            Title = title,
            Body = body,
            IsVerifiedPurchase = isVerifiedPurchase
        };
    }

    public void Update(int rating, string? title, string? body)
    {
        if (rating < 1 || rating > 5)
            throw new DomainException("Rating must be between 1 and 5.");
        Rating = rating;
        Title = title;
        Body = body;
    }
}
