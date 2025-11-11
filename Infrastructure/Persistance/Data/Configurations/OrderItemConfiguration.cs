using Domain.Entities.Order_Module;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.Property(oi => oi.Price)
            .HasColumnType("decimal(8,2)");

        builder.OwnsOne(oi => oi.ProductItemOrdered, p =>
        {
            p.Property(pi => pi.ProductId).IsRequired();
            p.Property(pi => pi.ProductName).HasMaxLength(100).IsRequired();
            p.Property(pi => pi.PictureUrl).HasMaxLength(200);
        });
    }
}
