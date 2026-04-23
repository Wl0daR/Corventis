using MediatR;
using NexusWMS.Application.Common.DTOs;

namespace NexusWMS.Application.Products.Queries.GetProductById;

/// <summary>Query that returns a single product by its identifier.</summary>
public sealed record GetProductByIdQuery(Guid Id) : IRequest<ProductDto>;
