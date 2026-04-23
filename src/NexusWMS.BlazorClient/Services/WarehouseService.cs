using NexusWMS.BlazorClient.Models;

namespace NexusWMS.BlazorClient.Services;

public interface IWarehouseService
{
    Task<List<WarehouseDto>?> GetAllAsync();
    Task<WarehouseDto?> GetByIdAsync(Guid id);
    Task<Guid?> CreateAsync(CreateWarehouseRequest request);
    Task UpdateAsync(UpdateWarehouseRequest request);
    Task DeactivateAsync(Guid id);
}

public sealed class WarehouseService(IApiClient api) : IWarehouseService
{
    public async Task<List<WarehouseDto>?> GetAllAsync()
    {
        var paged = await api.GetAsync<PagedResult<WarehouseDto>>("api/v1/warehouses?pageNumber=1&pageSize=1000");
        return paged?.Items;
    }

    public Task<WarehouseDto?> GetByIdAsync(Guid id) =>
        api.GetAsync<WarehouseDto>($"api/v1/warehouses/{id}");

    public async Task<Guid?> CreateAsync(CreateWarehouseRequest request) =>
        await api.PostAsync<CreateWarehouseRequest, Guid>("api/v1/warehouses", request);

    public async Task UpdateAsync(UpdateWarehouseRequest request) =>
        await api.PutAsync($"api/v1/warehouses/{request.Id}", request);

    public async Task DeactivateAsync(Guid id) =>
        await api.DeleteAsync($"api/v1/warehouses/{id}");
}
