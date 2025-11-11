using Domain.Entities.Order_Module;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class DeliveryMethodConfiguration : IEntityTypeConfiguration<DeliveryMethod>
{
    public void Configure(EntityTypeBuilder<DeliveryMethod> builder)
    {
        builder.Property(d => d.Cost)
            .HasColumnType("decimal(8,2)");

        builder.Property(d => d.ShortName)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(d => d.Description)
            .HasMaxLength(100);

        builder.Property(d => d.DeliveryTime)
            .HasMaxLength(50);
    }
}
