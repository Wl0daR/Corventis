using System.Net;
using FluentAssertions;

namespace NexusWMS.API.IntegrationTests;

public class StockControllerTests(ApiWebApplicationFactory factory) : IClassFixture<ApiWebApplicationFactory>
{
    [Fact]
    public async Task GetByWarehouse_ShouldReturn404_WhenWarehouseNotFound()
    {
        var client = factory.CreateClient();
        await client.AuthenticateAsync();

        var response = await client.GetAsync($"/api/v1/stock/warehouse/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetLowStock_ShouldReturn404_WhenWarehouseNotFound()
    {
        var client = factory.CreateClient();
        await client.AuthenticateAsync();

        var response = await client.GetAsync($"/api/v1/stock/warehouse/{Guid.NewGuid()}/low?threshold=10");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetByWarehouse_ShouldReturn401_WhenNotAuthenticated()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync($"/api/v1/stock/warehouse/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetByProduct_ShouldReturn200_WithEmptyList()
    {
        var client = factory.CreateClient();
        await client.AuthenticateAsync();

        var response = await client.GetAsync($"/api/v1/stock/product/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
