using Microsoft.EntityFrameworkCore;
using NexusWMS.Domain.Entities;
using NexusWMS.Domain.Enums;
using NexusWMS.Domain.Repositories;

namespace NexusWMS.Infrastructure.Persistence.Repositories;

/// <summary>EF Core implementation of <see cref="IPickingOrderRepository"/>.</summary>
internal sealed class PickingOrderRepository(NexusWmsDbContext context) : IPickingOrderRepository
{
    /// <inheritdoc/>
    public Task<PickingOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.PickingOrders
            .Include(o => o.Lines)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

    /// <inheritdoc/>
    public Task<PickingOrder?> GetByReferenceAsync(string referenceNumber, CancellationToken cancellationToken = default) =>
        context.PickingOrders
            .Include(o => o.Lines)
            .FirstOrDefaultAsync(o => o.ReferenceNumber == referenceNumber, cancellationToken);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<PickingOrder>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await context.PickingOrders
            .Include(o => o.Lines)
            .AsNoTracking()
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(cancellationToken);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<PickingOrder>> GetByWarehouseAsync(
        Guid warehouseId,
        PickingOrderStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        var query = context.PickingOrders
            .Include(o => o.Lines)
            .Where(o => o.WarehouseId == warehouseId);

        if (status.HasValue)
            query = query.Where(o => o.Status == status.Value);

        return await query.AsNoTracking().ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task AddAsync(PickingOrder order, CancellationToken cancellationToken = default) =>
        await context.PickingOrders.AddAsync(order, cancellationToken);

    /// <inheritdoc/>
    public void Update(PickingOrder order) =>
        context.PickingOrders.Update(order);
}
