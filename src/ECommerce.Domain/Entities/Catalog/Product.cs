using ECommerce.Domain.Common;
using ECommerce.Domain.Entities.Identity;
using ECommerce.Domain.Entities.Reviews;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.ValueObjects;

namespace ECommerce.Domain.Entities.Catalog;

public class Product : AuditableEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public Money BasePrice { get; private set; } = null!;
    public int StockQuantity { get; private set; }
    public Guid CategoryId { get; private set; }
    public Guid SellerId { get; private set; }
    public bool IsActive { get; private set; } = true;
    public double AverageRating { get; private set; }
    public int ReviewCount { get; private set; }

    public Category Category { get; private set; } = null!;
    public ApplicationUser Seller { get; private set; } = null!;
    public ICollection<ProductImage> Images { get; private set; } = new List<ProductImage>();
    public ICollection<ProductVariant> Variants { get; private set; } = new List<ProductVariant>();
    public ICollection<Review> Reviews { get; private set; } = new List<Review>();

    public static Product Create(string name, string slug, string description, Money basePrice, int stock, Guid categoryId, Guid sellerId)
    {
        if (stock < 0) throw new DomainException("Stock quantity cannot be negative.");
        return new Product
        {
            Name = name,
            Slug = slug.ToLowerInvariant(),
            Description = description,
            BasePrice = basePrice,
            StockQuantity = stock,
            CategoryId = categoryId,
            SellerId = sellerId
        };
    }

    public void Update(string name, string slug, string description, Money basePrice, int stock, Guid categoryId)
    {
        if (stock < 0) throw new DomainException("Stock quantity cannot be negative.");
        Name = name;
        Slug = slug.ToLowerInvariant();
        Description = description;
        BasePrice = basePrice;
        StockQuantity = stock;
        CategoryId = categoryId;
    }

    public void DecrementStock(int quantity)
    {
        if (quantity <= 0) throw new DomainException("Quantity must be positive.");
        if (StockQuantity < quantity)
            throw new BusinessRuleViolationException("InsufficientStock",
                $"Insufficient stock for product '{Name}'. Available: {StockQuantity}, Requested: {quantity}.");
        StockQuantity -= quantity;
    }

    public void IncrementStock(int quantity)
    {
        if (quantity <= 0) throw new DomainException("Quantity must be positive.");
        StockQuantity += quantity;
    }

    public void UpdateRating(double newAverage, int count)
    {
        AverageRating = Math.Round(newAverage, 1);
        ReviewCount = count;
    }

    public void SetActive(bool isActive) => IsActive = isActive;
}
