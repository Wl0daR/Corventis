namespace NexusWMS.Domain.Exceptions;

/// <summary>Thrown when a quantity value violates the non-negative constraint.</summary>
public sealed class InvalidQuantityException(int value)
    : DomainException($"Quantity must be greater than or equal to zero, but was {value}.")
{
    /// <summary>Gets the invalid quantity value.</summary>
    public int Value { get; } = value;
}
