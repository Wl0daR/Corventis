using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexusWMS.Domain.Entities;

namespace NexusWMS.Infrastructure.Persistence.Configurations;

/// <summary>EF Core mapping configuration for <see cref="Location"/>.</summary>
internal sealed class LocationConfiguration : IEntityTypeConfiguration<Location>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Location> builder)
    {
        builder.ToTable("locations");

        builder.HasKey(l => l.Id);
        builder.Property(l => l.Id).HasColumnName("id");

        builder.Property(l => l.WarehouseId)
            .HasColumnName("warehouse_id")
            .IsRequired();

        builder.Property(l => l.Aisle)
            .HasColumnName("aisle")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(l => l.Row)
            .HasColumnName("row")
            .IsRequired();

        builder.Property(l => l.Level)
            .HasColumnName("level")
            .IsRequired();

        builder.Property(l => l.MaxWeight)
            .HasColumnName("max_weight")
            .HasPrecision(10, 3)
            .IsRequired();

        builder.Property(l => l.IsOccupied)
            .HasColumnName("is_occupied")
            .IsRequired();

        // Composite unique index — no two slots in the same warehouse share aisle/row/level
        builder.HasIndex(l => new { l.WarehouseId, l.Aisle, l.Row, l.Level })
            .IsUnique()
            .HasDatabaseName("ux_locations_warehouse_slot");
    }
}
