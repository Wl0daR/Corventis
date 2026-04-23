using Microsoft.EntityFrameworkCore;
using NexusWMS.Domain.Entities;
using NexusWMS.Domain.Repositories;

namespace NexusWMS.Infrastructure.Persistence.Repositories;

/// <summary>EF Core implementation of <see cref="IWarehouseRepository"/>.</summary>
internal sealed class WarehouseRepository(NexusWmsDbContext context) : IWarehouseRepository
{
    /// <inheritdoc/>
    public Task<Warehouse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Warehouses
            .Include(w => w.Locations)
            .FirstOrDefaultAsync(w => w.Id == id, cancellationToken);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Warehouse>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await context.Warehouses
            .Include(w => w.Locations)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    /// <inheritdoc/>
    public async Task AddAsync(Warehouse warehouse, CancellationToken cancellationToken = default) =>
        await context.Warehouses.AddAsync(warehouse, cancellationToken);

    /// <inheritdoc/>
    public void Update(Warehouse warehouse) =>
        context.Warehouses.Update(warehouse);
}
