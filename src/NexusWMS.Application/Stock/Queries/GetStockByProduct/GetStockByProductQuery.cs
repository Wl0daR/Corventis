using MediatR;
using NexusWMS.Application.Common.DTOs;

namespace NexusWMS.Application.Stock.Queries.GetStockByProduct;

/// <summary>Query that returns all stock items for a given product across all locations.</summary>
public sealed record GetStockByProductQuery(Guid ProductId) : IRequest<IList<StockItemDto>>;
