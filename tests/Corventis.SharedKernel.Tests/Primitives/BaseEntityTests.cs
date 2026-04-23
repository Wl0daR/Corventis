using Corventis.SharedKernel.Primitives;
using FluentAssertions;

namespace Corventis.SharedKernel.Tests.Primitives;

file sealed class TestEntity : BaseEntity<Guid>
{
    public TestEntity(Guid id) : base(id) { }
    public void RaiseDomainEvent(IDomainEvent evt) => AddDomainEvent(evt);
}

file sealed record TestDomainEvent(string Data) : IDomainEvent;

public class BaseEntityTests
{
    [Fact]
    public void AddDomainEvent_AddsEventToCollection()
    {
        var entity = new TestEntity(Guid.NewGuid());
        var evt = new TestDomainEvent("test");
        entity.RaiseDomainEvent(evt);
        entity.DomainEvents.Should().ContainSingle()
            .Which.Should().BeOfType<TestDomainEvent>();
    }

    [Fact]
    public void ClearDomainEvents_RemovesAllEvents()
    {
        var entity = new TestEntity(Guid.NewGuid());
        entity.RaiseDomainEvent(new TestDomainEvent("a"));
        entity.RaiseDomainEvent(new TestDomainEvent("b"));
        entity.ClearDomainEvents();
        entity.DomainEvents.Should().BeEmpty();
    }

    [Fact]
    public void DomainEvents_IsReadOnly_CannotBeModifiedExternally()
    {
        var entity = new TestEntity(Guid.NewGuid());
        var events = entity.DomainEvents;
        var act = () => ((List<IDomainEvent>)events).Add(new TestDomainEvent("hack"));
        act.Should().Throw<InvalidCastException>();
    }
}
