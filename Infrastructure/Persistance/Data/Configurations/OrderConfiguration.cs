using Domain.Entities.Order_Module;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.Property(o => o.SubTotal)
            .HasColumnType("decimal(8,2)");

        builder.HasMany(o => o.Items)
            .WithOne()
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(o => o.DeliveryMethod)
            .WithMany()
            .HasForeignKey(o => o.DeliveryMethodId);

        builder.OwnsOne(o => o.ShippingAddress, sa =>
        {
            sa.Property(a => a.FirstName).HasMaxLength(50).IsRequired();
            sa.Property(a => a.LastName).HasMaxLength(50).IsRequired();
            sa.Property(a => a.Street).HasMaxLength(100).IsRequired();
            sa.Property(a => a.City).HasMaxLength(50).IsRequired();
            sa.Property(a => a.Country).HasMaxLength(50).IsRequired();
        });
    }
}
