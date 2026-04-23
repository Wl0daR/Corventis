using Microsoft.EntityFrameworkCore;
using NexusWMS.Domain.Entities;
using NexusWMS.Domain.Repositories;

namespace NexusWMS.Infrastructure.Persistence.Repositories;

/// <summary>EF Core implementation of <see cref="IStockItemRepository"/>.</summary>
internal sealed class StockItemRepository(NexusWmsDbContext context) : IStockItemRepository
{
    /// <inheritdoc/>
    public Task<StockItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.StockItems.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<StockItem>> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken = default) =>
        await context.StockItems
            .Where(s => s.ProductId == productId)
            .ToListAsync(cancellationToken);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<StockItem>> GetByLocationIdAsync(Guid locationId, CancellationToken cancellationToken = default) =>
        await context.StockItems
            .Where(s => s.LocationId == locationId)
            .ToListAsync(cancellationToken);

    /// <inheritdoc/>
    public Task<StockItem?> GetByProductAndLocationAsync(Guid productId, Guid locationId, CancellationToken cancellationToken = default) =>
        context.StockItems
            .FirstOrDefaultAsync(s => s.ProductId == productId && s.LocationId == locationId, cancellationToken);

    /// <inheritdoc/>
    public async Task AddAsync(StockItem stockItem, CancellationToken cancellationToken = default) =>
        await context.StockItems.AddAsync(stockItem, cancellationToken);

    /// <inheritdoc/>
    public void Update(StockItem stockItem) =>
        context.StockItems.Update(stockItem);
}
