using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities.Catalog;

public class Category : AuditableEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public string? ImageUrl { get; private set; }
    public string? ImagePublicId { get; private set; }
    public Guid? ParentCategoryId { get; private set; }
    public int DisplayOrder { get; private set; }

    public Category? ParentCategory { get; private set; }
    public ICollection<Category> SubCategories { get; private set; } = new List<Category>();
    public ICollection<Product> Products { get; private set; } = new List<Product>();

    public static Category Create(string name, string slug, Guid? parentCategoryId = null, string? description = null)
    {
        return new Category
        {
            Name = name,
            Slug = slug.ToLowerInvariant(),
            Description = description,
            ParentCategoryId = parentCategoryId
        };
    }

    public void Update(string name, string slug, string? description, int displayOrder)
    {
        Name = name;
        Slug = slug.ToLowerInvariant();
        Description = description;
        DisplayOrder = displayOrder;
    }

    public void UpdateImage(string url, string publicId)
    {
        ImageUrl = url;
        ImagePublicId = publicId;
    }
}
