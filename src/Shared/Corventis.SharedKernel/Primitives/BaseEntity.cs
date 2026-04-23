namespace Corventis.SharedKernel.Primitives;

/// <summary>Bazowa klasa dla wszystkich encji domenowych.</summary>
public abstract class BaseEntity<TId>
{
    private readonly List<IDomainEvent> _domainEvents = [];

    protected BaseEntity(TId id) => Id = id;
    protected BaseEntity() { } // dla EF Core

    public TId Id { get; protected set; } = default!;

    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    protected void AddDomainEvent(IDomainEvent domainEvent) =>
        _domainEvents.Add(domainEvent);

    public void ClearDomainEvents() => _domainEvents.Clear();
}
