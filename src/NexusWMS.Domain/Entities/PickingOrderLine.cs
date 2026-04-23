using NexusWMS.Domain.Exceptions;
using NexusWMS.Domain.ValueObjects;

namespace NexusWMS.Domain.Entities;

/// <summary>
/// Represents a single product line within a <see cref="PickingOrder"/>.
/// </summary>
public sealed class PickingOrderLine : BaseEntity<Guid>
{
    /// <summary>Gets the identifier of the parent picking order.</summary>
    public Guid PickingOrderId { get; private set; }

    /// <summary>Gets the identifier of the product to pick.</summary>
    public Guid ProductId { get; private set; }

    /// <summary>Gets the total requested quantity.</summary>
    public Quantity RequestedQty { get; private set; }

    /// <summary>Gets the quantity already picked.</summary>
    public Quantity PickedQty { get; private set; }

    /// <summary>Gets the identifier of the source location.</summary>
    public Guid LocationId { get; private set; }

    /// <summary>Gets whether this line has been fully picked.</summary>
    public bool IsComplete => PickedQty >= RequestedQty;

    private PickingOrderLine() { RequestedQty = Quantity.Zero; PickedQty = Quantity.Zero; }

    /// <summary>
    /// Creates a new <see cref="PickingOrderLine"/>.
    /// </summary>
    /// <param name="id">Unique identifier.</param>
    /// <param name="pickingOrderId">Parent order identifier.</param>
    /// <param name="productId">Product identifier.</param>
    /// <param name="requestedQty">Required quantity to pick.</param>
    /// <param name="locationId">Source location identifier.</param>
    public PickingOrderLine(Guid id, Guid pickingOrderId, Guid productId, Quantity requestedQty, Guid locationId)
    {
        Id = id;
        PickingOrderId = pickingOrderId;
        ProductId = productId;
        RequestedQty = requestedQty;
        PickedQty = Quantity.Zero;
        LocationId = locationId;
    }

    /// <summary>
    /// Records picking of a quantity for this line.
    /// </summary>
    /// <param name="qty">Quantity picked; must not exceed remaining unpicked amount.</param>
    /// <exception cref="InsufficientStockException">Thrown when <paramref name="qty"/> exceeds the remaining quantity to pick.</exception>
    public void Pick(Quantity qty)
    {
        var remaining = new Quantity(RequestedQty.Value - PickedQty.Value);
        if (qty > remaining)
            throw new InsufficientStockException(ProductId, qty.Value, remaining.Value);

        PickedQty = new Quantity(PickedQty.Value + qty.Value);
    }
}
