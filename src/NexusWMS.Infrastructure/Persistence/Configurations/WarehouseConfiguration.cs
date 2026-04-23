using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexusWMS.Domain.Entities;

namespace NexusWMS.Infrastructure.Persistence.Configurations;

/// <summary>EF Core mapping configuration for <see cref="Warehouse"/>.</summary>
internal sealed class WarehouseConfiguration : IEntityTypeConfiguration<Warehouse>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Warehouse> builder)
    {
        builder.ToTable("warehouses");

        builder.HasKey(w => w.Id);
        builder.Property(w => w.Id).HasColumnName("id");

        builder.Property(w => w.Name)
            .HasColumnName("name")
            .HasMaxLength(200)
            .IsRequired();

        builder.HasIndex(w => w.Name)
            .HasDatabaseName("ix_warehouses_name");

        builder.Property(w => w.Capacity)
            .HasColumnName("capacity")
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(w => w.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        // Address owned entity — columns flattened into the warehouses table
        builder.OwnsOne(w => w.Address, addr =>
        {
            addr.Property(a => a.Street)
                .HasColumnName("address_street")
                .HasMaxLength(300)
                .IsRequired();

            addr.Property(a => a.City)
                .HasColumnName("address_city")
                .HasMaxLength(100)
                .IsRequired();

            addr.Property(a => a.PostalCode)
                .HasColumnName("address_postal_code")
                .HasMaxLength(20)
                .IsRequired();

            addr.Property(a => a.Country)
                .HasColumnName("address_country")
                .HasMaxLength(100)
                .IsRequired();
        });

        builder.HasMany(w => w.Locations)
            .WithOne()
            .HasForeignKey(l => l.WarehouseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
