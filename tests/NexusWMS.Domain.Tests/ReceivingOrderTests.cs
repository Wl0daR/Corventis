using FluentAssertions;
using NexusWMS.Domain.Entities;
using NexusWMS.Domain.Enums;
using NexusWMS.Domain.Exceptions;
using NexusWMS.Domain.ValueObjects;

namespace NexusWMS.Domain.Tests;

public class ReceivingOrderTests
{
    private static ReceivingOrder CreateOrder() =>
        new(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), DateTime.UtcNow.AddDays(1));

    private static ReceivingOrderLine CreateLine(Guid orderId, int expectedQty) =>
        new(Guid.NewGuid(), orderId, Guid.NewGuid(), new Quantity(expectedQty));

    [Fact]
    public void Complete_ShouldSetStatusCompleted_WhenInProgress()
    {
        var order = CreateOrder();
        order.Start();

        order.Complete();

        order.Status.Should().Be(ReceivingOrderStatus.Completed);
        order.ReceivedAt.Should().NotBeNull();
    }

    [Fact]
    public void Complete_ShouldThrow_WhenStatusIsPending()
    {
        var order = CreateOrder();

        var act = () => order.Complete();

        act.Should().Throw<InvalidOrderStateException>();
    }

    [Fact]
    public void Complete_ShouldThrow_WhenStatusIsAlreadyCompleted()
    {
        var order = CreateOrder();
        order.Start();
        order.Complete();

        var act = () => order.Complete();

        act.Should().Throw<InvalidOrderStateException>();
    }

    [Fact]
    public void ReceiveItem_ShouldUpdateReceivedQty()
    {
        var order = CreateOrder();
        var line = CreateLine(order.Id, 10);
        order.AddLine(line);
        order.Start();

        line.Receive(new Quantity(7));

        line.ReceivedQty.Value.Should().Be(7);
        line.IsComplete.Should().BeFalse();
    }

    [Fact]
    public void ReceiveItem_ShouldMarkLineComplete_WhenFullyReceived()
    {
        var order = CreateOrder();
        var line = CreateLine(order.Id, 5);
        order.AddLine(line);
        order.Start();

        line.Receive(new Quantity(5));

        line.IsComplete.Should().BeTrue();
    }

    [Fact]
    public void AddLine_ShouldThrow_WhenOrderNotPending()
    {
        var order = CreateOrder();
        order.Start();
        var line = CreateLine(order.Id, 3);

        var act = () => order.AddLine(line);

        act.Should().Throw<InvalidOrderStateException>();
    }

    [Fact]
    public void Start_ShouldTransitionToInProgress()
    {
        var order = CreateOrder();

        order.Start();

        order.Status.Should().Be(ReceivingOrderStatus.InProgress);
    }

    [Fact]
    public void Cancel_ShouldThrow_WhenAlreadyCompleted()
    {
        var order = CreateOrder();
        order.Start();
        order.Complete();

        var act = () => order.Cancel();

        act.Should().Throw<InvalidOrderStateException>();
    }
}
