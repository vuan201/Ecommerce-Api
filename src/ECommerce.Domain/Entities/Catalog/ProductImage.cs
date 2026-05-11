using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities.Catalog;

public class ProductImage : BaseEntity
{
    public Guid ProductId { get; private set; }
    public string Url { get; private set; } = string.Empty;
    public string PublicId { get; private set; } = string.Empty;
    public bool IsPrimary { get; private set; }
    public int DisplayOrder { get; private set; }
    public string? AltText { get; private set; }

    public Product Product { get; private set; } = null!;

    public static ProductImage Create(Guid productId, string url, string publicId, bool isPrimary = false, int displayOrder = 0)
    {
        return new ProductImage
        {
            ProductId = productId,
            Url = url,
            PublicId = publicId,
            IsPrimary = isPrimary,
            DisplayOrder = displayOrder
        };
    }

    public void SetPrimary(bool isPrimary) => IsPrimary = isPrimary;
}
