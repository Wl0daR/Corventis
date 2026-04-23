using FluentAssertions;
using NexusWMS.Domain.Exceptions;
using NexusWMS.Domain.ValueObjects;

namespace NexusWMS.Domain.Tests;

public class QuantityTests
{
    [Fact]
    public void Create_ShouldSucceed_WithZero()
    {
        var act = () => new Quantity(0);

        act.Should().NotThrow();
    }

    [Fact]
    public void Create_ShouldSucceed_WithPositiveValue()
    {
        var qty = new Quantity(42);

        qty.Value.Should().Be(42);
    }

    [Fact]
    public void Create_ShouldThrow_WhenNegative()
    {
        var act = () => new Quantity(-1);

        act.Should().Throw<InvalidQuantityException>();
    }

    [Fact]
    public void Zero_ShouldHaveValueZero()
    {
        Quantity.Zero.Value.Should().Be(0);
    }

    [Fact]
    public void Addition_ShouldReturnSum()
    {
        var a = new Quantity(5);
        var b = new Quantity(3);

        var result = a + b;

        result.Value.Should().Be(8);
    }

    [Fact]
    public void Subtraction_ShouldReturnDifference()
    {
        var a = new Quantity(10);
        var b = new Quantity(4);

        var result = a - b;

        result.Value.Should().Be(6);
    }

    [Fact]
    public void Subtraction_ShouldThrow_WhenResultNegative()
    {
        var a = new Quantity(3);
        var b = new Quantity(5);

        var act = () => { var _ = a - b; };

        act.Should().Throw<InvalidQuantityException>();
    }

    [Fact]
    public void Equality_ShouldBeByValue()
    {
        var q1 = new Quantity(7);
        var q2 = new Quantity(7);

        q1.Should().Be(q2);
        (q1 == q2).Should().BeTrue();
    }

    [Fact]
    public void Comparison_GreaterThan_ShouldWork()
    {
        var big = new Quantity(10);
        var small = new Quantity(3);

        (big > small).Should().BeTrue();
        (small > big).Should().BeFalse();
    }

    [Fact]
    public void ImplicitConversion_ToInt_ShouldWork()
    {
        var qty = new Quantity(15);

        int value = qty;

        value.Should().Be(15);
    }
}
