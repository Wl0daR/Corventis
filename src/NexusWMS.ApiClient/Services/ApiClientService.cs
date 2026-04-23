using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using NexusWMS.ApiClient.Models;

namespace NexusWMS.ApiClient.Services;

public sealed class ApiClientService(IHttpClientFactory factory, ITokenStore tokenStore) : IApiClient
{
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

    private async Task<HttpClient> BuildAsync()
    {
        var client = factory.CreateClient("NexusWMS");
        var token = await tokenStore.GetTokenAsync();
        if (!string.IsNullOrEmpty(token))
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    public async Task<T?> GetAsync<T>(string url, CancellationToken ct = default)
    {
        var client = await BuildAsync();
        var resp = await client.GetAsync(url, ct);
        resp.EnsureSuccessStatusCode();
        var envelope = await resp.Content.ReadFromJsonAsync<ApiResponse<T>>(JsonOpts, ct);
        return envelope is { Success: true } ? envelope.Data : default;
    }

    public async Task<TResponse?> PostAsync<TRequest, TResponse>(string url, TRequest body, CancellationToken ct = default)
    {
        var client = await BuildAsync();
        var resp = await client.PostAsJsonAsync(url, body, JsonOpts, ct);
        resp.EnsureSuccessStatusCode();
        var envelope = await resp.Content.ReadFromJsonAsync<ApiResponse<TResponse>>(JsonOpts, ct);
        return envelope is { Success: true } ? envelope.Data : default;
    }

    public async Task PostAsync<TRequest>(string url, TRequest body, CancellationToken ct = default)
    {
        var client = await BuildAsync();
        var resp = await client.PostAsJsonAsync(url, body, JsonOpts, ct);
        resp.EnsureSuccessStatusCode();
    }

    public async Task PutAsync<TRequest>(string url, TRequest body, CancellationToken ct = default)
    {
        var client = await BuildAsync();
        var resp = await client.PutAsJsonAsync(url, body, JsonOpts, ct);
        resp.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(string url, CancellationToken ct = default)
    {
        var client = await BuildAsync();
        var resp = await client.DeleteAsync(url, ct);
        resp.EnsureSuccessStatusCode();
    }

    // ── Domain helpers ───────────────────────────────────────────────────────

    public async Task<List<WarehouseDto>> GetWarehousesAsync(CancellationToken ct = default)
    {
        var result = await GetAsync<PagedResult<WarehouseDto>>("api/v1/warehouses?pageNumber=1&pageSize=1000", ct);
        return result?.Items ?? [];
    }

    public async Task<List<ProductDto>> GetProductsAsync(string? search = null, CancellationToken ct = default)
    {
        var url = "api/v1/products?pageNumber=1&pageSize=1000";
        if (!string.IsNullOrWhiteSpace(search))
            url += $"&searchTerm={Uri.EscapeDataString(search)}";
        var result = await GetAsync<PagedResult<ProductDto>>(url, ct);
        return result?.Items ?? [];
    }

    public async Task<ProductDto?> GetProductBySkuAsync(string sku, CancellationToken ct = default)
    {
        var products = await GetProductsAsync(sku, ct);
        return products.FirstOrDefault(p => p.SKU.Equals(sku, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<List<StockItemDto>> GetStockByWarehouseAsync(Guid warehouseId, CancellationToken ct = default)
        => await GetAsync<List<StockItemDto>>($"api/v1/stock/warehouse/{warehouseId}", ct) ?? [];

    public async Task<List<StockItemDto>> SearchStockAsync(string query, CancellationToken ct = default)
    {
        // Search across all warehouses by getting products matching query then their stock
        var products = await GetProductsAsync(query, ct);
        var result = new List<StockItemDto>();
        foreach (var p in products.Take(10))
        {
            var stock = await GetAsync<List<StockItemDto>>($"api/v1/stock/product/{p.Id}", ct);
            if (stock is not null) result.AddRange(stock);
        }
        return result;
    }

    public async Task<List<LowStockItemDto>> GetLowStockAsync(int threshold = 10, CancellationToken ct = default)
        => await GetAsync<List<LowStockItemDto>>($"api/v1/stock/low?threshold={threshold}", ct) ?? [];

    public async Task<ReceivingOrderDto?> GetReceivingOrderAsync(Guid id, CancellationToken ct = default)
        => await GetAsync<ReceivingOrderDto>($"api/v1/receiving-orders/{id}", ct);

    public async Task<List<ReceivingOrderDto>> GetPendingReceivingOrdersAsync(CancellationToken ct = default)
    {
        var result = await GetAsync<List<ReceivingOrderDto>>("api/v1/receiving-orders/pending", ct);
        return result ?? [];
    }

    public async Task ReceiveItemAsync(Guid orderId, ReceiveItemRequest request, CancellationToken ct = default)
        => await PostAsync($"api/v1/receiving-orders/{orderId}/receive", request, ct);

    public async Task CompleteReceivingOrderAsync(Guid orderId, CancellationToken ct = default)
        => await PostAsync($"api/v1/receiving-orders/{orderId}/complete", new { }, ct);

    public async Task<PickingOrderDto?> GetPickingOrderAsync(Guid id, CancellationToken ct = default)
        => await GetAsync<PickingOrderDto>($"api/v1/picking-orders/{id}", ct);

    public async Task<List<PickingOrderDto>> GetOpenPickingOrdersAsync(CancellationToken ct = default)
    {
        var result = await GetAsync<List<PickingOrderDto>>("api/v1/picking-orders/open", ct);
        return result ?? [];
    }

    public async Task PickItemAsync(Guid orderId, PickItemRequest request, CancellationToken ct = default)
        => await PostAsync($"api/v1/picking-orders/{orderId}/pick", request, ct);

    public async Task CompletePickingOrderAsync(Guid orderId, CancellationToken ct = default)
        => await PostAsync($"api/v1/picking-orders/{orderId}/complete", new { }, ct);
}
