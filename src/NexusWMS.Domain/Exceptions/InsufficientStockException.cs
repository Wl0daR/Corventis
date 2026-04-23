namespace NexusWMS.Domain.Exceptions;

/// <summary>Thrown when a stock reservation or pick exceeds available quantity.</summary>
public sealed class InsufficientStockException(Guid productId, int requested, int available)
    : DomainException($"Insufficient stock for product '{productId}': requested {requested}, available {available}.")
{
    /// <summary>Gets the product identifier.</summary>
    public Guid ProductId { get; } = productId;

    /// <summary>Gets the requested quantity.</summary>
    public int Requested { get; } = requested;

    /// <summary>Gets the available quantity.</summary>
    public int Available { get; } = available;
}
