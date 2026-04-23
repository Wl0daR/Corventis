using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexusWMS.Domain.Entities;
using NexusWMS.Domain.Enums;

namespace NexusWMS.Infrastructure.Persistence.Configurations;

/// <summary>EF Core mapping configuration for <see cref="ReceivingOrder"/>.</summary>
internal sealed class ReceivingOrderConfiguration : IEntityTypeConfiguration<ReceivingOrder>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ReceivingOrder> builder)
    {
        builder.ToTable("receiving_orders");

        builder.HasKey(o => o.Id);
        builder.Property(o => o.Id).HasColumnName("id");

        builder.Property(o => o.WarehouseId)
            .HasColumnName("warehouse_id")
            .IsRequired();

        builder.Property(o => o.SupplierId)
            .HasColumnName("supplier_id")
            .IsRequired();

        builder.Property(o => o.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.HasIndex(o => o.Status)
            .HasDatabaseName("ix_receiving_orders_status");

        builder.HasIndex(o => o.WarehouseId)
            .HasDatabaseName("ix_receiving_orders_warehouse");

        builder.Property(o => o.ExpectedAt)
            .HasColumnName("expected_at")
            .IsRequired();

        builder.Property(o => o.ReceivedAt)
            .HasColumnName("received_at");

        builder.HasMany(o => o.Lines)
            .WithOne()
            .HasForeignKey(l => l.ReceivingOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Warehouse>()
            .WithMany()
            .HasForeignKey(o => o.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
