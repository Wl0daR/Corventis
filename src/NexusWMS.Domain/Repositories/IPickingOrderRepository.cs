using NexusWMS.Domain.Entities;
using NexusWMS.Domain.Enums;

namespace NexusWMS.Domain.Repositories;

/// <summary>
/// Persistence contract for <see cref="PickingOrder"/> aggregates.
/// </summary>
public interface IPickingOrderRepository
{
    /// <summary>Returns a picking order by its identifier, or <c>null</c> if not found.</summary>
    /// <param name="id">Picking order identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PickingOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Returns a picking order by its external reference number, or <c>null</c> if not found.</summary>
    /// <param name="referenceNumber">External reference number.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PickingOrder?> GetByReferenceAsync(string referenceNumber, CancellationToken cancellationToken = default);

    /// <summary>Returns all picking orders across all warehouses.</summary>
    Task<IReadOnlyList<PickingOrder>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns all picking orders for a given warehouse, optionally filtered by status.</summary>
    /// <param name="warehouseId">Warehouse identifier.</param>
    /// <param name="status">Optional status filter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<IReadOnlyList<PickingOrder>> GetByWarehouseAsync(
        Guid warehouseId,
        PickingOrderStatus? status = null,
        CancellationToken cancellationToken = default);

    /// <summary>Adds a new picking order to the store.</summary>
    /// <param name="order">Order to add.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task AddAsync(PickingOrder order, CancellationToken cancellationToken = default);

    /// <summary>Updates an existing picking order in the store.</summary>
    /// <param name="order">Order to update.</param>
    void Update(PickingOrder order);
}
