using MediatR;
using Microsoft.Extensions.Logging;
using NexusWMS.Application.Common.DTOs;
using NexusWMS.Application.Common.Mappings;
using NexusWMS.Domain.Repositories;

namespace NexusWMS.Application.Products.Queries.GetProductById;

/// <summary>Handles <see cref="GetProductByIdQuery"/>.</summary>
public sealed class GetProductByIdQueryHandler(
    IProductRepository productRepository,
    ILogger<GetProductByIdQueryHandler> logger)
    : IRequestHandler<GetProductByIdQuery, ProductDto>
{
    /// <inheritdoc/>
    public async Task<ProductDto> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        logger.LogDebug("Fetching product {ProductId}", request.Id);

        var product = await productRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Product '{request.Id}' not found.");

        return product.ToDto();
    }
}
