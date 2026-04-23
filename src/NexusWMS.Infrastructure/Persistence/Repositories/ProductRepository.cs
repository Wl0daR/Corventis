using Microsoft.EntityFrameworkCore;
using NexusWMS.Domain.Entities;
using NexusWMS.Domain.Repositories;
using NexusWMS.Domain.ValueObjects;

namespace NexusWMS.Infrastructure.Persistence.Repositories;

/// <summary>EF Core implementation of <see cref="IProductRepository"/>.</summary>
internal sealed class ProductRepository(NexusWmsDbContext context) : IProductRepository
{
    /// <inheritdoc/>
    public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    /// <inheritdoc/>
    public Task<Product?> GetBySkuAsync(SKU sku, CancellationToken cancellationToken = default) =>
        context.Products.FirstOrDefaultAsync(p => p.SKU.Value == sku.Value, cancellationToken);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Product>> GetAllAsync(string? category = null, CancellationToken cancellationToken = default)
    {
        var query = context.Products.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(p => p.Category == category);

        return await query.ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task AddAsync(Product product, CancellationToken cancellationToken = default) =>
        await context.Products.AddAsync(product, cancellationToken);

    /// <inheritdoc/>
    public void Update(Product product) =>
        context.Products.Update(product);
}
