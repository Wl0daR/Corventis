using NexusWMS.Domain.Entities;

namespace NexusWMS.Domain.Repositories;

/// <summary>
/// Persistence contract for <see cref="StockItem"/> aggregates.
/// </summary>
public interface IStockItemRepository
{
    /// <summary>Returns a stock item by its identifier, or <c>null</c> if not found.</summary>
    /// <param name="id">Stock item identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<StockItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Returns all stock items for a given product across all locations.</summary>
    /// <param name="productId">Product identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<IReadOnlyList<StockItem>> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken = default);

    /// <summary>Returns all stock items within a given location.</summary>
    /// <param name="locationId">Location identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<IReadOnlyList<StockItem>> GetByLocationIdAsync(Guid locationId, CancellationToken cancellationToken = default);

    /// <summary>Returns the stock item for a specific product at a specific location, or <c>null</c>.</summary>
    /// <param name="productId">Product identifier.</param>
    /// <param name="locationId">Location identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<StockItem?> GetByProductAndLocationAsync(Guid productId, Guid locationId, CancellationToken cancellationToken = default);

    /// <summary>Adds a new stock item to the store.</summary>
    /// <param name="stockItem">Stock item to add.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task AddAsync(StockItem stockItem, CancellationToken cancellationToken = default);

    /// <summary>Updates an existing stock item in the store.</summary>
    /// <param name="stockItem">Stock item to update.</param>
    void Update(StockItem stockItem);
}
