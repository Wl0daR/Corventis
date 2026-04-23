using MediatR;
using Microsoft.Extensions.Logging;
using NexusWMS.Application.Common.DTOs;
using NexusWMS.Application.Common.Mappings;
using NexusWMS.Domain.Repositories;

namespace NexusWMS.Application.Warehouses.Queries.GetWarehouseById;

/// <summary>Handles <see cref="GetWarehouseByIdQuery"/>.</summary>
public sealed class GetWarehouseByIdQueryHandler(
    IWarehouseRepository warehouseRepository,
    ILogger<GetWarehouseByIdQueryHandler> logger)
    : IRequestHandler<GetWarehouseByIdQuery, WarehouseDto>
{
    /// <inheritdoc/>
    public async Task<WarehouseDto> Handle(GetWarehouseByIdQuery request, CancellationToken cancellationToken)
    {
        logger.LogDebug("Fetching warehouse {WarehouseId}", request.Id);

        var warehouse = await warehouseRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Warehouse '{request.Id}' not found.");

        return warehouse.ToDto();
    }
}
