using Corventis.SharedKernel.Common;
using FluentAssertions;

namespace Corventis.SharedKernel.Tests.Common;

public class PagedResultTests
{
    [Theory]
    [InlineData(100, 10, 10)]
    [InlineData(101, 10, 11)]
    [InlineData(10, 10, 1)]
    [InlineData(0, 10, 0)]
    public void TotalPages_CalculatesCorrectly(int total, int pageSize, int expectedPages)
    {
        var result = new PagedResult<string>([], total, 1, pageSize);
        result.TotalPages.Should().Be(expectedPages);
    }

    [Fact]
    public void HasNextPage_WhenNotLastPage_ReturnsTrue()
    {
        var result = new PagedResult<string>([], 100, 1, 10);
        result.HasNextPage.Should().BeTrue();
    }

    [Fact]
    public void HasPreviousPage_WhenFirstPage_ReturnsFalse()
    {
        var result = new PagedResult<string>([], 100, 1, 10);
        result.HasPreviousPage.Should().BeFalse();
    }
}
