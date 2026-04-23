using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.JSInterop;
using NexusWMS.BlazorClient.Models;

namespace NexusWMS.BlazorClient.Services;

public interface IAuthService
{
    Task<bool> LoginAsync(string email, string password);
    Task LogoutAsync();
    Task<string?> GetTokenAsync();
    Task<string?> GetEmailAsync();
    Task<bool> IsAuthenticatedAsync();
}

public sealed class AuthService(IJSRuntime js, HttpClient http) : IAuthService
{
    private const string TokenKey = "nexuswms_token";
    private const string EmailKey = "nexuswms_email";

    public async Task<bool> LoginAsync(string email, string password)
    {
        var response = await http.PostAsJsonAsync("api/v1/auth/login",
            new LoginRequest { Email = email, Password = password });

        if (!response.IsSuccessStatusCode) return false;

        var result = await response.Content.ReadFromJsonAsync<ApiResponse<TokenResponse>>();
        if (result?.Success != true || result.Data is null) return false;

        await js.InvokeVoidAsync("localStorage.setItem", TokenKey, result.Data.AccessToken);
        await js.InvokeVoidAsync("localStorage.setItem", EmailKey, email);
        return true;
    }

    public async Task LogoutAsync()
    {
        await js.InvokeVoidAsync("localStorage.removeItem", TokenKey);
        await js.InvokeVoidAsync("localStorage.removeItem", EmailKey);
    }

    public async Task<string?> GetTokenAsync() =>
        await js.InvokeAsync<string?>("localStorage.getItem", TokenKey);

    public async Task<string?> GetEmailAsync() =>
        await js.InvokeAsync<string?>("localStorage.getItem", EmailKey);

    public async Task<bool> IsAuthenticatedAsync()
    {
        var token = await GetTokenAsync();
        if (string.IsNullOrEmpty(token)) return false;
        try
        {
            var parts = token.Split('.');
            if (parts.Length != 3) return false;
            var payload = parts[1];
            payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');
            var json = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(payload));
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.TryGetProperty("exp", out var expEl))
                return DateTimeOffset.FromUnixTimeSeconds(expEl.GetInt64()) > DateTimeOffset.UtcNow;
            return true;
        }
        catch { return false; }
    }
}
