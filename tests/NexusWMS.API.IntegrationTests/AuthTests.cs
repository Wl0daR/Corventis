using System.Net;
using System.Net.Http.Json;
using FluentAssertions;

namespace NexusWMS.API.IntegrationTests;

public class AuthTests(ApiWebApplicationFactory factory) : IClassFixture<ApiWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Login_ShouldReturn200_WithValidCredentials()
    {
        var response = await _client.PostAsJsonAsync("/api/v1/auth/login", new
        {
            Email = "admin@nexuswms.local",
            Password = "Admin123!"
        });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<ApiResponseDto<TokenResponseDto>>();
        body!.Success.Should().BeTrue();
        body.Data!.AccessToken.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Login_ShouldReturn401_WithWrongPassword()
    {
        var response = await _client.PostAsJsonAsync("/api/v1/auth/login", new
        {
            Email = "admin@nexuswms.local",
            Password = "wrongpassword"
        });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Login_ShouldReturn401_WithUnknownEmail()
    {
        var response = await _client.PostAsJsonAsync("/api/v1/auth/login", new
        {
            Email = "nobody@test.com",
            Password = "whatever"
        });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Register_ShouldReturn200_WithNewEmail()
    {
        var response = await _client.PostAsJsonAsync("/api/v1/auth/register", new
        {
            Email = $"user_{Guid.NewGuid():N}@test.com",
            Password = "Test123!",
            DisplayName = "Test User"
        });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Register_ShouldReturn400_WhenEmailAlreadyExists()
    {
        var email = $"dup_{Guid.NewGuid():N}@test.com";
        await _client.PostAsJsonAsync("/api/v1/auth/register", new
        {
            Email = email, Password = "Test123!", DisplayName = "First"
        });

        var response = await _client.PostAsJsonAsync("/api/v1/auth/register", new
        {
            Email = email, Password = "Test123!", DisplayName = "Second"
        });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
