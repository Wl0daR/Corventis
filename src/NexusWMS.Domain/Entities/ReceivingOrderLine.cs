using NexusWMS.Domain.ValueObjects;

namespace NexusWMS.Domain.Entities;

/// <summary>
/// Represents a single product line within a <see cref="ReceivingOrder"/>.
/// </summary>
public sealed class ReceivingOrderLine : BaseEntity<Guid>
{
    /// <summary>Gets the identifier of the parent receiving order.</summary>
    public Guid ReceivingOrderId { get; private set; }

    /// <summary>Gets the identifier of the expected product.</summary>
    public Guid ProductId { get; private set; }

    /// <summary>Gets the expected quantity to receive.</summary>
    public Quantity ExpectedQty { get; private set; }

    /// <summary>Gets the quantity actually received so far.</summary>
    public Quantity ReceivedQty { get; private set; }

    /// <summary>Gets whether this line has been fully received.</summary>
    public bool IsComplete => ReceivedQty >= ExpectedQty;

    private ReceivingOrderLine() { ExpectedQty = Quantity.Zero; ReceivedQty = Quantity.Zero; }

    /// <summary>
    /// Creates a new <see cref="ReceivingOrderLine"/>.
    /// </summary>
    /// <param name="id">Unique identifier.</param>
    /// <param name="receivingOrderId">Parent order identifier.</param>
    /// <param name="productId">Product identifier.</param>
    /// <param name="expectedQty">Expected quantity.</param>
    public ReceivingOrderLine(Guid id, Guid receivingOrderId, Guid productId, Quantity expectedQty)
    {
        Id = id;
        ReceivingOrderId = receivingOrderId;
        ProductId = productId;
        ExpectedQty = expectedQty;
        ReceivedQty = Quantity.Zero;
    }

    /// <summary>
    /// Records receipt of goods for this line.
    /// </summary>
    /// <param name="qty">Quantity received in this receipt event.</param>
    public void Receive(Quantity qty) =>
        ReceivedQty = new Quantity(ReceivedQty.Value + qty.Value);
}
