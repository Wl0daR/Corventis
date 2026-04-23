using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexusWMS.Domain.Entities;

namespace NexusWMS.Infrastructure.Persistence.Configurations;

/// <summary>EF Core mapping configuration for <see cref="StockItem"/>.</summary>
internal sealed class StockItemConfiguration : IEntityTypeConfiguration<StockItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<StockItem> builder)
    {
        builder.ToTable("stock_items");

        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).HasColumnName("id");

        builder.Property(s => s.ProductId)
            .HasColumnName("product_id")
            .IsRequired();

        builder.Property(s => s.LocationId)
            .HasColumnName("location_id")
            .IsRequired();

        // Quantity value object — persisted as int columns
        builder.OwnsOne(s => s.Quantity, q =>
            q.Property(x => x.Value).HasColumnName("quantity").IsRequired());

        builder.OwnsOne(s => s.ReservedQuantity, q =>
            q.Property(x => x.Value).HasColumnName("reserved_quantity").IsRequired());

        builder.Property(s => s.LastUpdated)
            .HasColumnName("last_updated")
            .IsRequired();

        // A product can only have one stock record per location
        builder.HasIndex(s => new { s.ProductId, s.LocationId })
            .IsUnique()
            .HasDatabaseName("ux_stock_items_product_location");

        builder.HasOne<Product>()
            .WithMany()
            .HasForeignKey(s => s.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Location>()
            .WithMany()
            .HasForeignKey(s => s.LocationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
