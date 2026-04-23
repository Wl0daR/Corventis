using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexusWMS.Domain.Entities;

namespace NexusWMS.Infrastructure.Persistence.Configurations;

/// <summary>EF Core mapping configuration for <see cref="Product"/>.</summary>
internal sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("products");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("id");

        // SKU value object — store only the string value
        builder.OwnsOne(p => p.SKU, sku =>
        {
            sku.Property(s => s.Value)
                .HasColumnName("sku")
                .HasMaxLength(50)
                .IsRequired();

            sku.HasIndex(s => s.Value)
                .IsUnique()
                .HasDatabaseName("ux_products_sku");
        });

        builder.Property(p => p.Name)
            .HasColumnName("name")
            .HasMaxLength(300)
            .IsRequired();

        builder.Property(p => p.Description)
            .HasColumnName("description")
            .HasMaxLength(1000);

        builder.Property(p => p.Barcode)
            .HasColumnName("barcode")
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(p => p.Barcode)
            .IsUnique()
            .HasDatabaseName("ux_products_barcode");

        builder.Property(p => p.Weight)
            .HasColumnName("weight")
            .HasPrecision(10, 4)
            .IsRequired();

        builder.Property(p => p.Category)
            .HasColumnName("category")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(p => p.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();
    }
}
