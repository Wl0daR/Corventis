using System.Net;
using System.Net.Http.Json;
using FluentAssertions;

namespace NexusWMS.API.IntegrationTests;

public class ProductsControllerTests(ApiWebApplicationFactory factory) : IClassFixture<ApiWebApplicationFactory>
{
    private async Task<HttpClient> AuthenticatedClientAsync()
    {
        var client = factory.CreateClient();
        await client.AuthenticateAsync();
        return client;
    }

    [Fact]
    public async Task GetAll_ShouldReturn200()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/v1/products");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Create_ShouldReturn201_WithValidPayload()
    {
        var client = await AuthenticatedClientAsync();
        var sku = $"TST{Guid.NewGuid():N}"[..10].ToUpper();

        var response = await client.PostAsJsonAsync("/api/v1/products", new
        {
            SKU = sku,
            Name = "Test Product",
            Description = (string?)null,
            Barcode = "1234567890",
            Weight = 0.5m,
            Category = "Electronics"
        });

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var body = await response.Content.ReadFromJsonAsync<ApiResponseDto<Guid>>();
        body!.Success.Should().BeTrue();
        body.Data.Should().NotBe(Guid.Empty);
    }

    [Fact]
    public async Task Create_ShouldReturn401_WhenNotAuthenticated()
    {
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/v1/products", new
        {
            SKU = "TESTSKU01", Name = "P", Barcode = "0",
            Weight = 1m, Category = "Test"
        });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetById_ShouldReturn404_WhenNotExists()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync($"/api/v1/products/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Create_ThenGetById_ShouldRoundTrip()
    {
        var client = await AuthenticatedClientAsync();
        var sku = $"TST{Guid.NewGuid():N}"[..10].ToUpper();

        var createResponse = await client.PostAsJsonAsync("/api/v1/products", new
        {
            SKU = sku,
            Name = "RT Product",
            Description = "Desc",
            Barcode = "9998887770",
            Weight = 2.5m,
            Category = "Tools"
        });
        createResponse.EnsureSuccessStatusCode();
        var created = await createResponse.Content.ReadFromJsonAsync<ApiResponseDto<Guid>>();
        var id = created!.Data;

        var getResponse = await client.GetAsync($"/api/v1/products/{id}");

        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
