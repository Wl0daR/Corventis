using NexusWMS.Domain.Entities;

namespace NexusWMS.Domain.Repositories;

/// <summary>
/// Persistence contract for <see cref="Warehouse"/> aggregates.
/// </summary>
public interface IWarehouseRepository
{
    /// <summary>Returns a warehouse by its identifier, or <c>null</c> if not found.</summary>
    /// <param name="id">Warehouse identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<Warehouse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Returns all warehouses.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<IReadOnlyList<Warehouse>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Adds a new warehouse to the store.</summary>
    /// <param name="warehouse">Warehouse to add.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task AddAsync(Warehouse warehouse, CancellationToken cancellationToken = default);

    /// <summary>Updates an existing warehouse in the store.</summary>
    /// <param name="warehouse">Warehouse to update.</param>
    void Update(Warehouse warehouse);
}
