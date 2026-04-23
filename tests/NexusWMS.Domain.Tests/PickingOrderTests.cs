using FluentAssertions;
using NexusWMS.Domain.Entities;
using NexusWMS.Domain.Enums;
using NexusWMS.Domain.Exceptions;
using NexusWMS.Domain.ValueObjects;

namespace NexusWMS.Domain.Tests;

public class PickingOrderTests
{
    private static PickingOrder CreateOrder() =>
        new(Guid.NewGuid(), Guid.NewGuid(), "REF-001");

    private static PickingOrderLine CreateLine(Guid orderId, int qty) =>
        new(Guid.NewGuid(), orderId, Guid.NewGuid(), new Quantity(qty), Guid.NewGuid());

    [Fact]
    public void Complete_ShouldThrow_WhenItemsNotPicked()
    {
        var order = CreateOrder();
        var line = CreateLine(order.Id, 5);
        order.AddLine(line);
        order.Start();

        var act = () => order.Complete();

        act.Should().Throw<InvalidOrderStateException>()
            .WithMessage("*unpicked lines remain*");
    }

    [Fact]
    public void Complete_ShouldSucceed_WhenAllLinesPicked()
    {
        var order = CreateOrder();
        var line = CreateLine(order.Id, 5);
        order.AddLine(line);
        order.Start();
        line.Pick(new Quantity(5));

        order.Complete();

        order.Status.Should().Be(PickingOrderStatus.Completed);
    }

    [Fact]
    public void Complete_ShouldThrow_WhenStatusIsPending()
    {
        var order = CreateOrder();

        var act = () => order.Complete();

        act.Should().Throw<InvalidOrderStateException>();
    }

    [Fact]
    public void Start_ShouldTransitionToInProgress()
    {
        var order = CreateOrder();

        order.Start();

        order.Status.Should().Be(PickingOrderStatus.InProgress);
    }

    [Fact]
    public void PickLine_ShouldThrow_WhenPickingMoreThanRemaining()
    {
        var order = CreateOrder();
        var line = CreateLine(order.Id, 3);
        order.AddLine(line);
        order.Start();

        var act = () => line.Pick(new Quantity(5));

        act.Should().Throw<InsufficientStockException>();
    }

    [Fact]
    public void PickLine_ShouldMarkLineComplete_WhenFullyPicked()
    {
        var order = CreateOrder();
        var line = CreateLine(order.Id, 4);
        order.AddLine(line);
        order.Start();

        line.Pick(new Quantity(4));

        line.IsComplete.Should().BeTrue();
        line.PickedQty.Value.Should().Be(4);
    }

    [Fact]
    public void Cancel_ShouldThrow_WhenAlreadyCompleted()
    {
        var order = CreateOrder();
        var line = CreateLine(order.Id, 1);
        order.AddLine(line);
        order.Start();
        line.Pick(new Quantity(1));
        order.Complete();

        var act = () => order.Cancel();

        act.Should().Throw<InvalidOrderStateException>();
    }
}
