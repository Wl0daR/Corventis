using MediatR;
using Microsoft.Extensions.Logging;
using NexusWMS.Application.Common.DTOs;
using NexusWMS.Application.Common.Mappings;
using NexusWMS.Domain.Repositories;

namespace NexusWMS.Application.Products.Queries.SearchProducts;

/// <summary>Handles <see cref="SearchProductsQuery"/>.</summary>
public sealed class SearchProductsQueryHandler(
    IProductRepository productRepository,
    ILogger<SearchProductsQueryHandler> logger)
    : IRequestHandler<SearchProductsQuery, PagedResult<ProductDto>>
{
    /// <inheritdoc/>
    public async Task<PagedResult<ProductDto>> Handle(SearchProductsQuery request, CancellationToken cancellationToken)
    {
        logger.LogDebug("Searching products term='{Term}' category='{Category}'", request.SearchTerm, request.Category);

        var products = await productRepository.GetAllAsync(request.Category, cancellationToken);

        var filtered = string.IsNullOrWhiteSpace(request.SearchTerm)
            ? products
            : [.. products.Where(p =>
                p.Name.Contains(request.SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                p.SKU.Value.Contains(request.SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                (p.Description?.Contains(request.SearchTerm, StringComparison.OrdinalIgnoreCase) ?? false))];

        var dtos = filtered.Select(p => p.ToDto()).ToList();
        return PagedResult<ProductDto>.Create(dtos, request.PageNumber, request.PageSize);
    }
}
