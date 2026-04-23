using NexusWMS.BlazorClient.Models;

namespace NexusWMS.BlazorClient.Services;

public interface IPickingOrderService
{
    Task<List<PickingOrderDto>?> GetAllAsync();
    Task<List<PickingOrderDto>?> GetOpenAsync();
    Task<PickingOrderDto?> GetByIdAsync(Guid id);
    Task<Guid?> CreateAsync(CreatePickingOrderRequest request);
    Task PickItemAsync(Guid orderId, PickItemRequest request);
    Task CompleteAsync(Guid orderId);
}

public sealed class PickingOrderService(IApiClient api) : IPickingOrderService
{
    public async Task<List<PickingOrderDto>?> GetAllAsync()
    {
        var paged = await api.GetAsync<PagedResult<PickingOrderDto>>("api/v1/picking-orders?pageNumber=1&pageSize=1000");
        return paged?.Items;
    }

    public Task<List<PickingOrderDto>?> GetOpenAsync() =>
        api.GetAsync<List<PickingOrderDto>>("api/v1/picking-orders/open");

    public Task<PickingOrderDto?> GetByIdAsync(Guid id) =>
        api.GetAsync<PickingOrderDto>($"api/v1/picking-orders/{id}");

    public async Task<Guid?> CreateAsync(CreatePickingOrderRequest request) =>
        await api.PostAsync<CreatePickingOrderRequest, Guid>("api/v1/picking-orders", request);

    public async Task PickItemAsync(Guid orderId, PickItemRequest request) =>
        await api.PostAsync($"api/v1/picking-orders/{orderId}/pick", request);

    public async Task CompleteAsync(Guid orderId) =>
        await api.PostAsync($"api/v1/picking-orders/{orderId}/complete", new { });
}
