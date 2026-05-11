using ECommerce.Domain.Entities.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Persistence.Configurations;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable("OrderItems");
        builder.HasKey(i => i.Id);
        builder.Property(i => i.ProductName).IsRequired().HasMaxLength(300);
        builder.Property(i => i.VariantName).HasMaxLength(200);

        builder.OwnsOne(i => i.UnitPrice, m =>
        {
            m.Property(x => x.Amount).HasColumnName("UnitPrice").HasPrecision(18, 2).IsRequired();
            m.Property(x => x.Currency).HasColumnName("Currency").HasMaxLength(10).IsRequired();
        });
        builder.OwnsOne(i => i.LineTotal, m =>
        {
            m.Property(x => x.Amount).HasColumnName("LineTotal").HasPrecision(18, 2).IsRequired();
            m.Property(x => x.Currency).HasColumnName("LineTotalCurrency").HasMaxLength(10).IsRequired();
        });
    }
}
