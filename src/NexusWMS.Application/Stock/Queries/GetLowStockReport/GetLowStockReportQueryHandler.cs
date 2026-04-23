using MediatR;
using Microsoft.Extensions.Logging;
using NexusWMS.Application.Common.DTOs;
using NexusWMS.Domain.Repositories;

namespace NexusWMS.Application.Stock.Queries.GetLowStockReport;

/// <summary>Handles <see cref="GetLowStockReportQuery"/>.</summary>
public sealed class GetLowStockReportQueryHandler(
    IWarehouseRepository warehouseRepository,
    IStockItemRepository stockItemRepository,
    IProductRepository productRepository,
    ILogger<GetLowStockReportQueryHandler> logger)
    : IRequestHandler<GetLowStockReportQuery, IList<LowStockItemDto>>
{
    /// <inheritdoc/>
    public async Task<IList<LowStockItemDto>> Handle(GetLowStockReportQuery request, CancellationToken cancellationToken)
    {
        logger.LogDebug("Low-stock report warehouse={WarehouseId} threshold={Threshold}", request.WarehouseId, request.Threshold);

        var warehouse = await warehouseRepository.GetByIdAsync(request.WarehouseId, cancellationToken)
            ?? throw new KeyNotFoundException($"Warehouse '{request.WarehouseId}' not found.");

        var locationIds = warehouse.Locations.Select(l => l.Id).ToHashSet();
        var result = new List<LowStockItemDto>();

        foreach (var locationId in locationIds)
        {
            var items = await stockItemRepository.GetByLocationIdAsync(locationId, cancellationToken);

            foreach (var item in items.Where(i => i.AvailableQuantity.Value <= request.Threshold))
            {
                var product = await productRepository.GetByIdAsync(item.ProductId, cancellationToken);
                if (product is null) continue;

                result.Add(new LowStockItemDto(
                    item.Id,
                    product.Id,
                    product.Name,
                    product.SKU.Value,
                    item.LocationId,
                    item.Quantity.Value,
                    item.ReservedQuantity.Value,
                    item.AvailableQuantity.Value));
            }
        }

        return result;
    }
}
