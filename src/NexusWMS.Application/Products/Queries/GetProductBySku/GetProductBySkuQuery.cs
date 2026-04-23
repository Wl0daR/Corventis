using MediatR;
using NexusWMS.Application.Common.DTOs;

namespace NexusWMS.Application.Products.Queries.GetProductBySku;

/// <summary>Query that returns a single product by its SKU string.</summary>
public sealed record GetProductBySkuQuery(string SKU) : IRequest<ProductDto>;
