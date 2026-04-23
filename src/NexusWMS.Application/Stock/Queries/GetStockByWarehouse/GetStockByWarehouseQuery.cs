using MediatR;
using NexusWMS.Application.Common.DTOs;

namespace NexusWMS.Application.Stock.Queries.GetStockByWarehouse;

/// <summary>Query that returns all stock items in a given warehouse.</summary>
public sealed record GetStockByWarehouseQuery(Guid WarehouseId) : IRequest<IList<StockItemDto>>;
