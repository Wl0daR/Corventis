using NexusWMS.Domain.Enums;
using NexusWMS.Domain.Exceptions;

namespace NexusWMS.Domain.Entities;

/// <summary>
/// Represents an inbound goods receipt from a supplier, composed of one or more product lines.
/// </summary>
public sealed class ReceivingOrder : BaseEntity<Guid>
{
    private readonly List<ReceivingOrderLine> _lines = [];

    /// <summary>Gets the identifier of the destination warehouse.</summary>
    public Guid WarehouseId { get; private set; }

    /// <summary>Gets the identifier of the supplier.</summary>
    public Guid SupplierId { get; private set; }

    /// <summary>Gets the current status of the receiving order.</summary>
    public ReceivingOrderStatus Status { get; private set; }

    /// <summary>Gets the expected arrival date/time (UTC).</summary>
    public DateTime ExpectedAt { get; private set; }

    /// <summary>Gets the actual receipt date/time (UTC), or <c>null</c> if not yet received.</summary>
    public DateTime? ReceivedAt { get; private set; }

    /// <summary>Gets a read-only view of the order lines.</summary>
    public IReadOnlyCollection<ReceivingOrderLine> Lines => _lines.AsReadOnly();

    private ReceivingOrder() { }

    /// <summary>
    /// Creates a new <see cref="ReceivingOrder"/> in <see cref="ReceivingOrderStatus.Pending"/> state.
    /// </summary>
    /// <param name="id">Unique identifier.</param>
    /// <param name="warehouseId">Destination warehouse identifier.</param>
    /// <param name="supplierId">Supplier identifier.</param>
    /// <param name="expectedAt">Expected arrival time (UTC).</param>
    public ReceivingOrder(Guid id, Guid warehouseId, Guid supplierId, DateTime expectedAt)
    {
        Id = id;
        WarehouseId = warehouseId;
        SupplierId = supplierId;
        Status = ReceivingOrderStatus.Pending;
        ExpectedAt = expectedAt;
    }

    /// <summary>
    /// Adds a product line to the receiving order.
    /// </summary>
    /// <param name="line">The line to add.</param>
    /// <exception cref="InvalidOrderStateException">Thrown when the order is not in <see cref="ReceivingOrderStatus.Pending"/> state.</exception>
    public void AddLine(ReceivingOrderLine line)
    {
        EnsureStatus(ReceivingOrderStatus.Pending, nameof(AddLine));
        _lines.Add(line);
    }

    /// <summary>
    /// Transitions the order to <see cref="ReceivingOrderStatus.InProgress"/>.
    /// </summary>
    /// <exception cref="InvalidOrderStateException">Thrown when the order is not in <see cref="ReceivingOrderStatus.Pending"/> state.</exception>
    public void Start()
    {
        EnsureStatus(ReceivingOrderStatus.Pending, nameof(Start));
        Status = ReceivingOrderStatus.InProgress;
    }

    /// <summary>
    /// Marks the order as fully received and transitions to <see cref="ReceivingOrderStatus.Completed"/>.
    /// </summary>
    /// <exception cref="InvalidOrderStateException">Thrown when the order is not in <see cref="ReceivingOrderStatus.InProgress"/> state.</exception>
    public void Complete()
    {
        EnsureStatus(ReceivingOrderStatus.InProgress, nameof(Complete));
        Status = ReceivingOrderStatus.Completed;
        ReceivedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Cancels the receiving order.
    /// </summary>
    /// <exception cref="InvalidOrderStateException">Thrown when the order is already completed or cancelled.</exception>
    public void Cancel()
    {
        if (Status is ReceivingOrderStatus.Completed or ReceivingOrderStatus.Cancelled)
            throw new InvalidOrderStateException(Id, Status.ToString(), nameof(Cancel));

        Status = ReceivingOrderStatus.Cancelled;
    }

    private void EnsureStatus(ReceivingOrderStatus required, string operation)
    {
        if (Status != required)
            throw new InvalidOrderStateException(Id, Status.ToString(), operation);
    }
}
