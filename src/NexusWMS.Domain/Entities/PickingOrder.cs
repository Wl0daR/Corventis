using NexusWMS.Domain.Enums;
using NexusWMS.Domain.Exceptions;

namespace NexusWMS.Domain.Entities;

/// <summary>
/// Represents an outbound picking task, directing warehouse staff to collect products from locations.
/// </summary>
public sealed class PickingOrder : BaseEntity<Guid>
{
    private readonly List<PickingOrderLine> _lines = [];

    /// <summary>Gets the identifier of the warehouse where picking takes place.</summary>
    public Guid WarehouseId { get; private set; }

    /// <summary>Gets the external reference number (e.g. sales order number).</summary>
    public string ReferenceNumber { get; private set; }

    /// <summary>Gets the current status of the picking order.</summary>
    public PickingOrderStatus Status { get; private set; }

    /// <summary>Gets the UTC timestamp when this order was created.</summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>Gets a read-only view of the picking lines.</summary>
    public IReadOnlyCollection<PickingOrderLine> Lines => _lines.AsReadOnly();

    private PickingOrder() { ReferenceNumber = string.Empty; }

    /// <summary>
    /// Creates a new <see cref="PickingOrder"/> in <see cref="PickingOrderStatus.Pending"/> state.
    /// </summary>
    /// <param name="id">Unique identifier.</param>
    /// <param name="warehouseId">Warehouse identifier.</param>
    /// <param name="referenceNumber">External reference number.</param>
    public PickingOrder(Guid id, Guid warehouseId, string referenceNumber)
    {
        Id = id;
        WarehouseId = warehouseId;
        ReferenceNumber = referenceNumber;
        Status = PickingOrderStatus.Pending;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Adds a product line to the picking order.
    /// </summary>
    /// <param name="line">The line to add.</param>
    /// <exception cref="InvalidOrderStateException">Thrown when the order is not in <see cref="PickingOrderStatus.Pending"/> state.</exception>
    public void AddLine(PickingOrderLine line)
    {
        EnsureStatus(PickingOrderStatus.Pending, nameof(AddLine));
        _lines.Add(line);
    }

    /// <summary>
    /// Transitions the order to <see cref="PickingOrderStatus.InProgress"/>.
    /// </summary>
    /// <exception cref="InvalidOrderStateException">Thrown when the order is not <see cref="PickingOrderStatus.Pending"/>.</exception>
    public void Start()
    {
        EnsureStatus(PickingOrderStatus.Pending, nameof(Start));
        Status = PickingOrderStatus.InProgress;
    }

    /// <summary>
    /// Completes the picking order once all lines have been picked.
    /// </summary>
    /// <exception cref="InvalidOrderStateException">
    /// Thrown when the order is not <see cref="PickingOrderStatus.InProgress"/>,
    /// or when not all lines are complete.
    /// </exception>
    public void Complete()
    {
        EnsureStatus(PickingOrderStatus.InProgress, nameof(Complete));

        if (_lines.Exists(l => !l.IsComplete))
            throw new InvalidOrderStateException(Id, Status.ToString(), $"{nameof(Complete)} — unpicked lines remain");

        Status = PickingOrderStatus.Completed;
    }

    /// <summary>
    /// Cancels the picking order.
    /// </summary>
    /// <exception cref="InvalidOrderStateException">Thrown when the order is already completed or cancelled.</exception>
    public void Cancel()
    {
        if (Status is PickingOrderStatus.Completed or PickingOrderStatus.Cancelled)
            throw new InvalidOrderStateException(Id, Status.ToString(), nameof(Cancel));

        Status = PickingOrderStatus.Cancelled;
    }

    private void EnsureStatus(PickingOrderStatus required, string operation)
    {
        if (Status != required)
            throw new InvalidOrderStateException(Id, Status.ToString(), operation);
    }
}
