using NexusWMS.BlazorClient.Models;

namespace NexusWMS.BlazorClient.Services;

public interface IProductService
{
    Task<List<ProductDto>?> GetAllAsync();
    Task<ProductDto?> GetByIdAsync(Guid id);
    Task<Guid?> CreateAsync(CreateProductRequest request);
    Task UpdateAsync(UpdateProductRequest request);
}

public sealed class ProductService(IApiClient api) : IProductService
{
    public async Task<List<ProductDto>?> GetAllAsync()
    {
        var paged = await api.GetAsync<PagedResult<ProductDto>>("api/v1/products?pageNumber=1&pageSize=1000");
        return paged?.Items;
    }

    public Task<ProductDto?> GetByIdAsync(Guid id) =>
        api.GetAsync<ProductDto>($"api/v1/products/{id}");

    public async Task<Guid?> CreateAsync(CreateProductRequest request) =>
        await api.PostAsync<CreateProductRequest, Guid>("api/v1/products", request);

    public async Task UpdateAsync(UpdateProductRequest request) =>
        await api.PutAsync($"api/v1/products/{request.Id}", request);
}
