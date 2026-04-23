using FluentAssertions;
using NexusWMS.Domain.Exceptions;
using NexusWMS.Domain.ValueObjects;

namespace NexusWMS.Domain.Tests;

public class SkuTests
{
    [Theory]
    [InlineData("ABC")]
    [InlineData("ABC123")]
    [InlineData("ABCDEFGHIJ1234567890")]
    [InlineData("ABC-DEF")]
    [InlineData("ABC-DEF-GHI")]
    [InlineData("A1B-C2D")]
    public void Create_ShouldSucceed_WithValidFormat(string value)
    {
        var act = () => new SKU(value);

        act.Should().NotThrow();
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("AB")]
    [InlineData("abc")]
    [InlineData("abc123")]
    [InlineData("ABC-")]
    [InlineData("-ABC")]
    [InlineData("ABC--DEF")]
    [InlineData("ABCDEFGHIJ12345678901")]
    public void Create_ShouldThrow_WhenInvalidFormat(string value)
    {
        var act = () => new SKU(value);

        act.Should().Throw<InvalidSkuException>();
    }

    [Fact]
    public void Equality_ShouldBeByValue()
    {
        var sku1 = new SKU("ABC123");
        var sku2 = new SKU("ABC123");

        sku1.Should().Be(sku2);
        (sku1 == sku2).Should().BeTrue();
    }

    [Fact]
    public void Equality_ShouldNotBeEqual_WhenDifferentValues()
    {
        var sku1 = new SKU("ABC123");
        var sku2 = new SKU("XYZ999");

        sku1.Should().NotBe(sku2);
    }

    [Fact]
    public void ImplicitConversion_ShouldReturnValue()
    {
        var sku = new SKU("TEST123");

        string value = sku;

        value.Should().Be("TEST123");
    }

    [Fact]
    public void ExplicitConversion_ShouldCreateSku()
    {
        var sku = (SKU)"TEST123";

        sku.Value.Should().Be("TEST123");
    }

    [Fact]
    public void ToString_ShouldReturnValue()
    {
        var sku = new SKU("PROD-001");

        sku.ToString().Should().Be("PROD-001");
    }
}
