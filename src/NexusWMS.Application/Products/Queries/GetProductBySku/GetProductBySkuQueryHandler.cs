using MediatR;
using Microsoft.Extensions.Logging;
using NexusWMS.Application.Common.DTOs;
using NexusWMS.Application.Common.Mappings;
using NexusWMS.Domain.Repositories;
using NexusWMS.Domain.ValueObjects;

namespace NexusWMS.Application.Products.Queries.GetProductBySku;

/// <summary>Handles <see cref="GetProductBySkuQuery"/>.</summary>
public sealed class GetProductBySkuQueryHandler(
    IProductRepository productRepository,
    ILogger<GetProductBySkuQueryHandler> logger)
    : IRequestHandler<GetProductBySkuQuery, ProductDto>
{
    /// <inheritdoc/>
    public async Task<ProductDto> Handle(GetProductBySkuQuery request, CancellationToken cancellationToken)
    {
        logger.LogDebug("Fetching product by SKU {SKU}", request.SKU);

        var sku = new SKU(request.SKU);
        var product = await productRepository.GetBySkuAsync(sku, cancellationToken)
            ?? throw new KeyNotFoundException($"Product with SKU '{request.SKU}' not found.");

        return product.ToDto();
    }
}
