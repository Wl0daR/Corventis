namespace NexusWMS.Domain.Exceptions;

/// <summary>Thrown when a stock placement is attempted at an already-occupied location.</summary>
public sealed class LocationOccupiedException(Guid locationId)
    : DomainException($"Location '{locationId}' is already occupied.")
{
    /// <summary>Gets the location identifier.</summary>
    public Guid LocationId { get; } = locationId;
}
