using FluentAssertions;
using NexusWMS.Domain.Entities;
using NexusWMS.Domain.Exceptions;
using NexusWMS.Domain.ValueObjects;

namespace NexusWMS.Domain.Tests;

public class StockItemTests
{
    private static StockItem CreateStockItem(int quantity) =>
        new(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), new Quantity(quantity));

    [Fact]
    public void Reserve_ShouldDecreaseAvailableQuantity()
    {
        var item = CreateStockItem(10);

        item.Reserve(4);

        item.AvailableQuantity.Value.Should().Be(6);
        item.ReservedQuantity.Value.Should().Be(4);
        item.Quantity.Value.Should().Be(10);
    }

    [Fact]
    public void Reserve_ShouldThrow_WhenInsufficientQuantity()
    {
        var item = CreateStockItem(5);

        var act = () => item.Reserve(10);

        act.Should().Throw<InsufficientStockException>();
    }

    [Fact]
    public void Reserve_ShouldThrow_WhenReservingExactlyMoreThanAvailable()
    {
        var item = CreateStockItem(3);
        item.Reserve(3);

        var act = () => item.Reserve(1);

        act.Should().Throw<InsufficientStockException>();
    }

    [Fact]
    public void Pick_ShouldDeductFromQuantityAndReservation()
    {
        var item = CreateStockItem(10);
        item.Reserve(5);

        item.Pick(5);

        item.Quantity.Value.Should().Be(5);
        item.ReservedQuantity.Value.Should().Be(0);
    }

    [Fact]
    public void Pick_ShouldThrow_WhenPickingMoreThanReserved()
    {
        var item = CreateStockItem(10);
        item.Reserve(3);

        var act = () => item.Pick(5);

        act.Should().Throw<InsufficientStockException>();
    }

    [Fact]
    public void AddStock_ShouldIncreaseQuantity()
    {
        var item = CreateStockItem(5);

        item.AddStock(10);

        item.Quantity.Value.Should().Be(15);
    }

    [Fact]
    public void ReleaseReservation_ShouldDecreaseReservedQuantity()
    {
        var item = CreateStockItem(10);
        item.Reserve(6);

        item.ReleaseReservation(4);

        item.ReservedQuantity.Value.Should().Be(2);
        item.AvailableQuantity.Value.Should().Be(8);
    }

    [Fact]
    public void ReleaseReservation_ShouldThrow_WhenReleasingMoreThanReserved()
    {
        var item = CreateStockItem(10);
        item.Reserve(2);

        var act = () => item.ReleaseReservation(5);

        act.Should().Throw<InsufficientStockException>();
    }
}
