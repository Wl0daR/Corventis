using NexusWMS.BlazorClient.Models;

namespace NexusWMS.BlazorClient.Services;

public interface IReceivingOrderService
{
    Task<List<ReceivingOrderDto>?> GetAllAsync();
    Task<List<ReceivingOrderDto>?> GetPendingAsync();
    Task<ReceivingOrderDto?> GetByIdAsync(Guid id);
    Task<Guid?> CreateAsync(CreateReceivingOrderRequest request);
    Task ReceiveItemAsync(Guid orderId, ReceiveItemRequest request);
    Task CompleteAsync(Guid orderId);
}

public sealed class ReceivingOrderService(IApiClient api) : IReceivingOrderService
{
    public async Task<List<ReceivingOrderDto>?> GetAllAsync()
    {
        var paged = await api.GetAsync<PagedResult<ReceivingOrderDto>>("api/v1/receiving-orders?pageNumber=1&pageSize=1000");
        return paged?.Items;
    }

    public Task<List<ReceivingOrderDto>?> GetPendingAsync() =>
        api.GetAsync<List<ReceivingOrderDto>>("api/v1/receiving-orders/pending");

    public Task<ReceivingOrderDto?> GetByIdAsync(Guid id) =>
        api.GetAsync<ReceivingOrderDto>($"api/v1/receiving-orders/{id}");

    public async Task<Guid?> CreateAsync(CreateReceivingOrderRequest request) =>
        await api.PostAsync<CreateReceivingOrderRequest, Guid>("api/v1/receiving-orders", request);

    public async Task ReceiveItemAsync(Guid orderId, ReceiveItemRequest request) =>
        await api.PostAsync($"api/v1/receiving-orders/{orderId}/receive", request);

    public async Task CompleteAsync(Guid orderId) =>
        await api.PostAsync($"api/v1/receiving-orders/{orderId}/complete", new { });
}
