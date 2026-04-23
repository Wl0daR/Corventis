using NexusWMS.Domain.Entities;
using NexusWMS.Domain.ValueObjects;

namespace NexusWMS.Domain.Repositories;

/// <summary>
/// Persistence contract for <see cref="Product"/> aggregates.
/// </summary>
public interface IProductRepository
{
    /// <summary>Returns a product by its identifier, or <c>null</c> if not found.</summary>
    /// <param name="id">Product identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Returns a product by its SKU, or <c>null</c> if not found.</summary>
    /// <param name="sku">SKU value object.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<Product?> GetBySkuAsync(SKU sku, CancellationToken cancellationToken = default);

    /// <summary>Returns all products, optionally filtered by category.</summary>
    /// <param name="category">Optional category filter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<IReadOnlyList<Product>> GetAllAsync(string? category = null, CancellationToken cancellationToken = default);

    /// <summary>Adds a new product to the store.</summary>
    /// <param name="product">Product to add.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task AddAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>Updates an existing product in the store.</summary>
    /// <param name="product">Product to update.</param>
    void Update(Product product);
}
