using Corventis.SharedKernel.ValueObjects;
using FluentAssertions;

namespace Corventis.SharedKernel.Tests.ValueObjects;

public class AddressTests
{
    [Fact]
    public void Empty_ReturnsAddressWithEmptyFields()
    {
        var address = Address.Empty;
        address.Street.Should().BeEmpty();
        address.City.Should().BeEmpty();
    }

    [Fact]
    public void Equality_SameValues_AreEqual()
    {
        var a = new Address("ul. Testowa 1", "Warszawa", "00-001", "PL");
        var b = new Address("ul. Testowa 1", "Warszawa", "00-001", "PL");
        a.Should().Be(b);
    }

    [Fact]
    public void Equality_DifferentCity_AreNotEqual()
    {
        var a = new Address("ul. Testowa 1", "Warszawa", "00-001", "PL");
        var b = new Address("ul. Testowa 1", "Kraków", "30-001", "PL");
        a.Should().NotBe(b);
    }
}
