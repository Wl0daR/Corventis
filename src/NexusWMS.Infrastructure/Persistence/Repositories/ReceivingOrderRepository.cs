using Microsoft.EntityFrameworkCore;
using NexusWMS.Domain.Entities;
using NexusWMS.Domain.Enums;
using NexusWMS.Domain.Repositories;

namespace NexusWMS.Infrastructure.Persistence.Repositories;

/// <summary>EF Core implementation of <see cref="IReceivingOrderRepository"/>.</summary>
internal sealed class ReceivingOrderRepository(NexusWmsDbContext context) : IReceivingOrderRepository
{
    /// <inheritdoc/>
    public Task<ReceivingOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.ReceivingOrders
            .Include(o => o.Lines)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<ReceivingOrder>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await context.ReceivingOrders
            .Include(o => o.Lines)
            .AsNoTracking()
            .OrderByDescending(o => o.ExpectedAt)
            .ToListAsync(cancellationToken);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<ReceivingOrder>> GetByWarehouseAsync(
        Guid warehouseId,
        ReceivingOrderStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        var query = context.ReceivingOrders
            .Include(o => o.Lines)
            .Where(o => o.WarehouseId == warehouseId);

        if (status.HasValue)
            query = query.Where(o => o.Status == status.Value);

        return await query.AsNoTracking().ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task AddAsync(ReceivingOrder order, CancellationToken cancellationToken = default) =>
        await context.ReceivingOrders.AddAsync(order, cancellationToken);

    /// <inheritdoc/>
    public void Update(ReceivingOrder order) =>
        context.ReceivingOrders.Update(order);
}
