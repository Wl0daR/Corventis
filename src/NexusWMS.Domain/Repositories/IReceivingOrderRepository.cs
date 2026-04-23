using NexusWMS.Domain.Entities;
using NexusWMS.Domain.Enums;

namespace NexusWMS.Domain.Repositories;

/// <summary>
/// Persistence contract for <see cref="ReceivingOrder"/> aggregates.
/// </summary>
public interface IReceivingOrderRepository
{
    /// <summary>Returns a receiving order by its identifier, or <c>null</c> if not found.</summary>
    /// <param name="id">Receiving order identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<ReceivingOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Returns all receiving orders across all warehouses.</summary>
    Task<IReadOnlyList<ReceivingOrder>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns all receiving orders for a given warehouse, optionally filtered by status.</summary>
    /// <param name="warehouseId">Warehouse identifier.</param>
    /// <param name="status">Optional status filter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<IReadOnlyList<ReceivingOrder>> GetByWarehouseAsync(
        Guid warehouseId,
        ReceivingOrderStatus? status = null,
        CancellationToken cancellationToken = default);

    /// <summary>Adds a new receiving order to the store.</summary>
    /// <param name="order">Order to add.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task AddAsync(ReceivingOrder order, CancellationToken cancellationToken = default);

    /// <summary>Updates an existing receiving order in the store.</summary>
    /// <param name="order">Order to update.</param>
    void Update(ReceivingOrder order);
}
