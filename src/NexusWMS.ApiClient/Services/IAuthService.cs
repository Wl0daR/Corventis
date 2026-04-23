using System.Net.Http.Json;
using NexusWMS.ApiClient.Models;

namespace NexusWMS.ApiClient.Services;

public interface IAuthService
{
    Task<bool> LoginAsync(string email, string password, CancellationToken ct = default);
    Task LogoutAsync();
    Task<bool> IsAuthenticatedAsync();
    Task<string?> GetEmailAsync();
}

public sealed class AuthService(IHttpClientFactory factory, ITokenStore tokenStore) : IAuthService
{
    private static readonly System.Text.Json.JsonSerializerOptions JsonOpts =
        new(System.Text.Json.JsonSerializerDefaults.Web);

    public async Task<bool> LoginAsync(string email, string password, CancellationToken ct = default)
    {
        var client = factory.CreateClient("NexusWMS");
        var resp = await client.PostAsJsonAsync("api/v1/auth/login",
            new LoginRequest { Email = email, Password = password }, JsonOpts, ct);

        if (!resp.IsSuccessStatusCode) return false;

        var result = await resp.Content.ReadFromJsonAsync<ApiResponse<TokenResponse>>(JsonOpts, ct);
        if (result?.Success != true || result.Data is null) return false;

        await tokenStore.SetTokenAsync(result.Data.AccessToken);
        await tokenStore.SetEmailAsync(email);
        return true;
    }

    public async Task LogoutAsync() => await tokenStore.ClearAsync();

    public Task<bool> IsAuthenticatedAsync() => tokenStore.IsAuthenticatedAsync();

    public Task<string?> GetEmailAsync() => tokenStore.GetEmailAsync();
}
