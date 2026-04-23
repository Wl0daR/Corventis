using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexusWMS.Domain.Entities;

namespace NexusWMS.Infrastructure.Persistence.Configurations;

/// <summary>EF Core mapping configuration for <see cref="PickingOrderLine"/>.</summary>
internal sealed class PickingOrderLineConfiguration : IEntityTypeConfiguration<PickingOrderLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PickingOrderLine> builder)
    {
        builder.ToTable("picking_order_lines");

        builder.HasKey(l => l.Id);
        builder.Property(l => l.Id).HasColumnName("id");

        builder.Property(l => l.PickingOrderId)
            .HasColumnName("picking_order_id")
            .IsRequired();

        builder.Property(l => l.ProductId)
            .HasColumnName("product_id")
            .IsRequired();

        builder.Property(l => l.LocationId)
            .HasColumnName("location_id")
            .IsRequired();

        builder.OwnsOne(l => l.RequestedQty, q =>
            q.Property(x => x.Value).HasColumnName("requested_qty").IsRequired());

        builder.OwnsOne(l => l.PickedQty, q =>
            q.Property(x => x.Value).HasColumnName("picked_qty").IsRequired());

        builder.HasOne<Product>()
            .WithMany()
            .HasForeignKey(l => l.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Location>()
            .WithMany()
            .HasForeignKey(l => l.LocationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
