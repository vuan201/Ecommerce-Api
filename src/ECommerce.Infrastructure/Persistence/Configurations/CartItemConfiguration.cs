using ECommerce.Domain.Entities.Cart;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Persistence.Configurations;

public class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
{
    public void Configure(EntityTypeBuilder<CartItem> builder)
    {
        builder.ToTable("CartItems");
        builder.HasKey(ci => ci.Id);

        builder.Property(ci => ci.ProductName).IsRequired().HasMaxLength(200);
        builder.Property(ci => ci.VariantName).HasMaxLength(100);
        builder.Property(ci => ci.ImageUrl).HasMaxLength(500);
        builder.Property(ci => ci.Slug).IsRequired().HasMaxLength(200);

        builder.OwnsOne(ci => ci.UnitPrice, m =>
        {
            m.Property(x => x.Amount).HasColumnName("UnitPrice_Amount").HasPrecision(18, 2).IsRequired();
            m.Property(x => x.Currency).HasColumnName("UnitPrice_Currency").HasMaxLength(3).IsRequired();
        });
    }
}
