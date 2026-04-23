using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexusWMS.Domain.Entities;

namespace NexusWMS.Infrastructure.Persistence.Configurations;

/// <summary>EF Core mapping configuration for <see cref="ReceivingOrderLine"/>.</summary>
internal sealed class ReceivingOrderLineConfiguration : IEntityTypeConfiguration<ReceivingOrderLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ReceivingOrderLine> builder)
    {
        builder.ToTable("receiving_order_lines");

        builder.HasKey(l => l.Id);
        builder.Property(l => l.Id).HasColumnName("id");

        builder.Property(l => l.ReceivingOrderId)
            .HasColumnName("receiving_order_id")
            .IsRequired();

        builder.Property(l => l.ProductId)
            .HasColumnName("product_id")
            .IsRequired();

        builder.OwnsOne(l => l.ExpectedQty, q =>
            q.Property(x => x.Value).HasColumnName("expected_qty").IsRequired());

        builder.OwnsOne(l => l.ReceivedQty, q =>
            q.Property(x => x.Value).HasColumnName("received_qty").IsRequired());

        builder.HasOne<Product>()
            .WithMany()
            .HasForeignKey(l => l.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
