using MediatR;
using Microsoft.Extensions.Logging;
using NexusWMS.Application.Common.DTOs;
using NexusWMS.Application.Common.Mappings;
using NexusWMS.Domain.Repositories;

namespace NexusWMS.Application.Warehouses.Queries.GetAllWarehouses;

/// <summary>Handles <see cref="GetAllWarehousesQuery"/>.</summary>
public sealed class GetAllWarehousesQueryHandler(
    IWarehouseRepository warehouseRepository,
    ILogger<GetAllWarehousesQueryHandler> logger)
    : IRequestHandler<GetAllWarehousesQuery, PagedResult<WarehouseDto>>
{
    /// <inheritdoc/>
    public async Task<PagedResult<WarehouseDto>> Handle(GetAllWarehousesQuery request, CancellationToken cancellationToken)
    {
        logger.LogDebug("Fetching all warehouses page {Page}/{Size}", request.PageNumber, request.PageSize);

        var warehouses = await warehouseRepository.GetAllAsync(cancellationToken);
        var dtos = warehouses.Select(w => w.ToDto()).ToList();

        return PagedResult<WarehouseDto>.Create(dtos, request.PageNumber, request.PageSize);
    }
}
