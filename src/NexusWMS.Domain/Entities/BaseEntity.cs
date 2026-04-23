namespace NexusWMS.Domain.Entities;

/// <summary>
/// Abstract base class for all domain entities, providing a strongly-typed identifier.
/// </summary>
/// <typeparam name="TId">The type of the entity's identifier.</typeparam>
public abstract class BaseEntity<TId>
{
    /// <summary>Gets the unique identifier of the entity.</summary>
    public TId Id { get; protected set; } = default!;
}
