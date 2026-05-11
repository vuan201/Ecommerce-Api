using ECommerce.Domain.Entities.Orders;
using ECommerce.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Persistence.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");
        builder.HasKey(o => o.Id);
        builder.Property(o => o.OrderNumber).IsRequired().HasMaxLength(50);
        builder.HasIndex(o => o.OrderNumber).IsUnique();
        builder.Property(o => o.Status).HasConversion<string>().HasMaxLength(30);
        builder.Property(o => o.CouponCode).HasMaxLength(50);
        builder.Property(o => o.Notes).HasMaxLength(1000);
        builder.Property(o => o.CancellationReason).HasMaxLength(500);
        builder.HasQueryFilter(o => !o.IsDeleted);

        builder.OwnsOne(o => o.SubTotal, m =>
        {
            m.Property(x => x.Amount).HasColumnName("SubTotal").HasPrecision(18, 2).IsRequired();
            m.Property(x => x.Currency).HasColumnName("SubTotalCurrency").HasMaxLength(10).IsRequired();
        });
        builder.OwnsOne(o => o.ShippingCost, m =>
        {
            m.Property(x => x.Amount).HasColumnName("ShippingCost").HasPrecision(18, 2).IsRequired();
            m.Property(x => x.Currency).HasColumnName("ShippingCostCurrency").HasMaxLength(10).IsRequired();
        });
        builder.OwnsOne(o => o.DiscountAmount, m =>
        {
            m.Property(x => x.Amount).HasColumnName("DiscountAmount").HasPrecision(18, 2).IsRequired();
            m.Property(x => x.Currency).HasColumnName("DiscountCurrency").HasMaxLength(10).IsRequired();
        });
        builder.OwnsOne(o => o.Total, m =>
        {
            m.Property(x => x.Amount).HasColumnName("Total").HasPrecision(18, 2).IsRequired();
            m.Property(x => x.Currency).HasColumnName("TotalCurrency").HasMaxLength(10).IsRequired();
        });

        builder.HasMany(o => o.Items)
            .WithOne(i => i.Order)
            .HasForeignKey(i => i.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(o => o.Buyer)
            .WithMany(u => u.Orders)
            .HasForeignKey(o => o.BuyerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
