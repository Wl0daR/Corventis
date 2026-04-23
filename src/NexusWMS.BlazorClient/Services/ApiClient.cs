using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using NexusWMS.BlazorClient.Models;

namespace NexusWMS.BlazorClient.Services;

public interface IApiClient
{
    Task<T?> GetAsync<T>(string url);
    Task<TResponse?> PostAsync<TRequest, TResponse>(string url, TRequest body);
    Task PostAsync<TRequest>(string url, TRequest body);
    Task PutAsync<TRequest>(string url, TRequest body);
    Task DeleteAsync(string url);
}

public sealed class ApiClient(HttpClient http, IAuthService auth) : IApiClient
{
    private static readonly JsonSerializerOptions _jsonOpts = new(JsonSerializerDefaults.Web);

    private async Task PrepareAsync()
    {
        var token = await auth.GetTokenAsync();
        if (!string.IsNullOrEmpty(token))
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    public async Task<T?> GetAsync<T>(string url)
    {
        await PrepareAsync();
        var resp = await http.GetAsync(url);
        resp.EnsureSuccessStatusCode();
        var envelope = await resp.Content.ReadFromJsonAsync<ApiResponse<T>>(_jsonOpts);
        return envelope is { Success: true } ? envelope.Data : default;
    }

    public async Task<TResponse?> PostAsync<TRequest, TResponse>(string url, TRequest body)
    {
        await PrepareAsync();
        var resp = await http.PostAsJsonAsync(url, body, _jsonOpts);
        resp.EnsureSuccessStatusCode();
        var envelope = await resp.Content.ReadFromJsonAsync<ApiResponse<TResponse>>(_jsonOpts);
        return envelope is { Success: true } ? envelope.Data : default;
    }

    public async Task PostAsync<TRequest>(string url, TRequest body)
    {
        await PrepareAsync();
        var resp = await http.PostAsJsonAsync(url, body, _jsonOpts);
        resp.EnsureSuccessStatusCode();
    }

    public async Task PutAsync<TRequest>(string url, TRequest body)
    {
        await PrepareAsync();
        var resp = await http.PutAsJsonAsync(url, body, _jsonOpts);
        resp.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(string url)
    {
        await PrepareAsync();
        var resp = await http.DeleteAsync(url);
        resp.EnsureSuccessStatusCode();
    }
}
