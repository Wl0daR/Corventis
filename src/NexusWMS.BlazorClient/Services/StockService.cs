using NexusWMS.BlazorClient.Models;

namespace NexusWMS.BlazorClient.Services;

public interface IStockService
{
    Task<List<StockItemDto>?> GetByWarehouseAsync(Guid warehouseId);
    Task<List<StockItemDto>?> GetByProductAsync(Guid productId);
    Task<List<LowStockItemDto>?> GetLowStockAsync(int threshold = 10);
}

public sealed class StockService(IApiClient api) : IStockService
{
    public Task<List<StockItemDto>?> GetByWarehouseAsync(Guid warehouseId) =>
        api.GetAsync<List<StockItemDto>>($"api/v1/stock/warehouse/{warehouseId}");

    public Task<List<StockItemDto>?> GetByProductAsync(Guid productId) =>
        api.GetAsync<List<StockItemDto>>($"api/v1/stock/product/{productId}");

    public Task<List<LowStockItemDto>?> GetLowStockAsync(int threshold = 10) =>
        api.GetAsync<List<LowStockItemDto>>($"api/v1/stock/low?threshold={threshold}");
}
