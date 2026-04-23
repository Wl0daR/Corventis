using MediatR;
using NexusWMS.Application.Common.DTOs;

namespace NexusWMS.Application.Products.Queries.SearchProducts;

/// <summary>Query that searches products by a free-text term and/or category with pagination.</summary>
public sealed record SearchProductsQuery(
    string? SearchTerm,
    string? Category,
    int PageNumber = 1,
    int PageSize = 20) : IRequest<PagedResult<ProductDto>>;
