using MediatR;
using Microsoft.Extensions.Logging;
using NexusWMS.Application.Common.DTOs;
using NexusWMS.Application.Common.Mappings;
using NexusWMS.Domain.Repositories;

namespace NexusWMS.Application.Stock.Queries.GetStockByWarehouse;

/// <summary>Handles <see cref="GetStockByWarehouseQuery"/>.</summary>
public sealed class GetStockByWarehouseQueryHandler(
    IWarehouseRepository warehouseRepository,
    IStockItemRepository stockItemRepository,
    ILogger<GetStockByWarehouseQueryHandler> logger)
    : IRequestHandler<GetStockByWarehouseQuery, IList<StockItemDto>>
{
    /// <inheritdoc/>
    public async Task<IList<StockItemDto>> Handle(GetStockByWarehouseQuery request, CancellationToken cancellationToken)
    {
        logger.LogDebug("Fetching stock for warehouse {WarehouseId}", request.WarehouseId);

        var warehouse = await warehouseRepository.GetByIdAsync(request.WarehouseId, cancellationToken)
            ?? throw new KeyNotFoundException($"Warehouse '{request.WarehouseId}' not found.");

        var locationIds = warehouse.Locations.Select(l => l.Id).ToHashSet();

        var allItems = new List<StockItemDto>();
        foreach (var locationId in locationIds)
        {
            var items = await stockItemRepository.GetByLocationIdAsync(locationId, cancellationToken);
            allItems.AddRange(items.Select(s => s.ToDto()));
        }

        return allItems;
    }
}
