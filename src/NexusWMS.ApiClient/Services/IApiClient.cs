using NexusWMS.ApiClient.Models;

namespace NexusWMS.ApiClient.Services;

public interface IApiClient
{
    Task<T?> GetAsync<T>(string url, CancellationToken ct = default);
    Task<TResponse?> PostAsync<TRequest, TResponse>(string url, TRequest body, CancellationToken ct = default);
    Task PostAsync<TRequest>(string url, TRequest body, CancellationToken ct = default);
    Task PutAsync<TRequest>(string url, TRequest body, CancellationToken ct = default);
    Task DeleteAsync(string url, CancellationToken ct = default);

    // Warehouse
    Task<List<WarehouseDto>> GetWarehousesAsync(CancellationToken ct = default);

    // Product
    Task<List<ProductDto>> GetProductsAsync(string? search = null, CancellationToken ct = default);
    Task<ProductDto?> GetProductBySkuAsync(string sku, CancellationToken ct = default);

    // Stock
    Task<List<StockItemDto>> GetStockByWarehouseAsync(Guid warehouseId, CancellationToken ct = default);
    Task<List<StockItemDto>> SearchStockAsync(string query, CancellationToken ct = default);
    Task<List<LowStockItemDto>> GetLowStockAsync(int threshold = 10, CancellationToken ct = default);

    // Receiving orders
    Task<ReceivingOrderDto?> GetReceivingOrderAsync(Guid id, CancellationToken ct = default);
    Task<List<ReceivingOrderDto>> GetPendingReceivingOrdersAsync(CancellationToken ct = default);
    Task ReceiveItemAsync(Guid orderId, ReceiveItemRequest request, CancellationToken ct = default);
    Task CompleteReceivingOrderAsync(Guid orderId, CancellationToken ct = default);

    // Picking orders
    Task<PickingOrderDto?> GetPickingOrderAsync(Guid id, CancellationToken ct = default);
    Task<List<PickingOrderDto>> GetOpenPickingOrdersAsync(CancellationToken ct = default);
    Task PickItemAsync(Guid orderId, PickItemRequest request, CancellationToken ct = default);
    Task CompletePickingOrderAsync(Guid orderId, CancellationToken ct = default);
}
