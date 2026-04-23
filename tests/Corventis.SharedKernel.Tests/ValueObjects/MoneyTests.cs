using Corventis.SharedKernel.ValueObjects;
using FluentAssertions;

namespace Corventis.SharedKernel.Tests.ValueObjects;

public class MoneyTests
{
    [Fact]
    public void Add_SameCurrency_ReturnsCorrectSum()
    {
        var a = new Money(100m, "PLN");
        var b = new Money(50m, "PLN");
        var result = a + b;
        result.Amount.Should().Be(150m);
        result.Currency.Should().Be("PLN");
    }

    [Fact]
    public void Add_DifferentCurrencies_ThrowsInvalidOperationException()
    {
        var pln = new Money(100m, "PLN");
        var eur = new Money(50m, "EUR");
        var act = () => pln + eur;
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Multiply_ReturnsCorrectValue()
    {
        var money = new Money(100m, "PLN");
        var result = money * 1.23m;
        result.Amount.Should().Be(123m);
    }

    [Fact]
    public void WithVat_23Percent_ReturnsCorrectGrossAmount()
    {
        var net = new Money(100m, "PLN");
        var gross = net.WithVat(0.23m);
        gross.Amount.Should().Be(123m);
    }

    [Fact]
    public void Zero_ReturnsMoneyWithZeroAmount()
    {
        var zero = Money.Zero("PLN");
        zero.Amount.Should().Be(0m);
        zero.Currency.Should().Be("PLN");
    }

    [Fact]
    public void Equality_SameAmountAndCurrency_AreEqual()
    {
        var a = new Money(100m, "PLN");
        var b = new Money(100m, "PLN");
        a.Should().Be(b);
    }
}
