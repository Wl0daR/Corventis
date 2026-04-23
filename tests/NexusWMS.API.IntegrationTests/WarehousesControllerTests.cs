using System.Net;
using System.Net.Http.Json;
using FluentAssertions;

namespace NexusWMS.API.IntegrationTests;

public class WarehousesControllerTests(ApiWebApplicationFactory factory) : IClassFixture<ApiWebApplicationFactory>
{
    private async Task<HttpClient> AuthenticatedClientAsync()
    {
        var client = factory.CreateClient();
        await client.AuthenticateAsync();
        return client;
    }

    [Fact]
    public async Task GetAll_ShouldReturn200_WithoutAuth()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/v1/warehouses");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Create_ShouldReturn201_WithValidPayload()
    {
        var client = await AuthenticatedClientAsync();

        var response = await client.PostAsJsonAsync("/api/v1/warehouses", new
        {
            Name = "Test Warehouse",
            Street = "ul. Testowa 1",
            City = "Warszawa",
            PostalCode = "00-001",
            Country = "PL",
            Capacity = 500.0m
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

        var response = await client.PostAsJsonAsync("/api/v1/warehouses", new
        {
            Name = "WH", Street = "St", City = "City",
            PostalCode = "00-000", Country = "PL", Capacity = 100m
        });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetById_ShouldReturn404_WhenNotExists()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync($"/api/v1/warehouses/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Create_ThenGetById_ShouldRoundTrip()
    {
        var client = await AuthenticatedClientAsync();
        var createResponse = await client.PostAsJsonAsync("/api/v1/warehouses", new
        {
            Name = "RT Warehouse",
            Street = "Main St",
            City = "Kraków",
            PostalCode = "30-001",
            Country = "PL",
            Capacity = 2000m
        });
        createResponse.EnsureSuccessStatusCode();
        var created = await createResponse.Content.ReadFromJsonAsync<ApiResponseDto<Guid>>();
        var id = created!.Data;

        var getResponse = await client.GetAsync($"/api/v1/warehouses/{id}");

        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await getResponse.Content.ReadFromJsonAsync<ApiResponseDto<WarehouseDto>>();
        body!.Data!.Name.Should().Be("RT Warehouse");
        body.Data.City.Should().Be("Kraków");
    }
}
