using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexusWMS.Domain.Entities;

namespace NexusWMS.Infrastructure.Persistence.Configurations;

/// <summary>EF Core mapping configuration for <see cref="PickingOrder"/>.</summary>
internal sealed class PickingOrderConfiguration : IEntityTypeConfiguration<PickingOrder>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PickingOrder> builder)
    {
        builder.ToTable("picking_orders");

        builder.HasKey(o => o.Id);
        builder.Property(o => o.Id).HasColumnName("id");

        builder.Property(o => o.WarehouseId)
            .HasColumnName("warehouse_id")
            .IsRequired();

        builder.Property(o => o.ReferenceNumber)
            .HasColumnName("reference_number")
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(o => o.ReferenceNumber)
            .IsUnique()
            .HasDatabaseName("ux_picking_orders_reference");

        builder.HasIndex(o => o.WarehouseId)
            .HasDatabaseName("ix_picking_orders_warehouse");

        builder.Property(o => o.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.HasIndex(o => o.Status)
            .HasDatabaseName("ix_picking_orders_status");

        builder.Property(o => o.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.HasMany(o => o.Lines)
            .WithOne()
            .HasForeignKey(l => l.PickingOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Warehouse>()
            .WithMany()
            .HasForeignKey(o => o.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
