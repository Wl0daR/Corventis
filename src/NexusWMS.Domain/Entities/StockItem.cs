using NexusWMS.Domain.Exceptions;
using NexusWMS.Domain.ValueObjects;

namespace NexusWMS.Domain.Entities;

/// <summary>
/// Represents the current stock of a product at a specific warehouse location.
/// </summary>
public sealed class StockItem : BaseEntity<Guid>
{
    /// <summary>Gets the identifier of the product.</summary>
    public Guid ProductId { get; private set; }

    /// <summary>Gets the identifier of the storage location.</summary>
    public Guid LocationId { get; private set; }

    /// <summary>Gets the total on-hand quantity.</summary>
    public Quantity Quantity { get; private set; }

    /// <summary>Gets the quantity already reserved for picking orders.</summary>
    public Quantity ReservedQuantity { get; private set; }

    /// <summary>Gets the UTC timestamp of the last stock movement.</summary>
    public DateTime LastUpdated { get; private set; }

    /// <summary>Gets the quantity available for new reservations (Quantity − ReservedQuantity).</summary>
    public Quantity AvailableQuantity => new(Quantity.Value - ReservedQuantity.Value);

    private StockItem() { Quantity = Quantity.Zero; ReservedQuantity = Quantity.Zero; }

    /// <summary>
    /// Creates a new <see cref="StockItem"/> instance.
    /// </summary>
    /// <param name="id">Unique identifier.</param>
    /// <param name="productId">Product identifier.</param>
    /// <param name="locationId">Location identifier.</param>
    /// <param name="quantity">Initial on-hand quantity.</param>
    public StockItem(Guid id, Guid productId, Guid locationId, Quantity quantity)
    {
        Id = id;
        ProductId = productId;
        LocationId = locationId;
        Quantity = quantity;
        ReservedQuantity = Quantity.Zero;
        LastUpdated = DateTime.UtcNow;
    }

    /// <summary>
    /// Reserves a quantity of stock for a picking order, reducing available stock.
    /// </summary>
    /// <param name="qty">Amount to reserve; must be &gt; 0.</param>
    /// <exception cref="InsufficientStockException">Thrown when available stock is less than <paramref name="qty"/>.</exception>
    public void Reserve(int qty)
    {
        var requested = new Quantity(qty);
        if (requested > AvailableQuantity)
            throw new InsufficientStockException(ProductId, qty, AvailableQuantity.Value);

        ReservedQuantity = new Quantity(ReservedQuantity.Value + qty);
        LastUpdated = DateTime.UtcNow;
    }

    /// <summary>
    /// Releases a previously reserved quantity (e.g. when a picking order is cancelled).
    /// </summary>
    /// <param name="qty">Amount to release; must not exceed current reservation.</param>
    /// <exception cref="InsufficientStockException">Thrown when releasing more than is reserved.</exception>
    public void ReleaseReservation(int qty)
    {
        if (qty > ReservedQuantity.Value)
            throw new InsufficientStockException(ProductId, qty, ReservedQuantity.Value);

        ReservedQuantity = new Quantity(ReservedQuantity.Value - qty);
        LastUpdated = DateTime.UtcNow;
    }

    /// <summary>
    /// Adds received goods to the on-hand quantity.
    /// </summary>
    /// <param name="qty">Amount received; must be &gt; 0.</param>
    public void AddStock(int qty)
    {
        Quantity = new Quantity(Quantity.Value + qty);
        LastUpdated = DateTime.UtcNow;
    }

    /// <summary>
    /// Deducts a picked quantity from both on-hand and reserved quantities.
    /// </summary>
    /// <param name="qty">Amount picked; must not exceed reserved quantity.</param>
    /// <exception cref="InsufficientStockException">Thrown when picking more than is reserved.</exception>
    public void Pick(int qty)
    {
        if (qty > ReservedQuantity.Value)
            throw new InsufficientStockException(ProductId, qty, ReservedQuantity.Value);

        Quantity = new Quantity(Quantity.Value - qty);
        ReservedQuantity = new Quantity(ReservedQuantity.Value - qty);
        LastUpdated = DateTime.UtcNow;
    }
}
