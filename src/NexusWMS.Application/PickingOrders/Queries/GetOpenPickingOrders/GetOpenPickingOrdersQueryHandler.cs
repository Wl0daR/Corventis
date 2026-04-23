using MediatR;
using Microsoft.Extensions.Logging;
using NexusWMS.Application.Common.DTOs;
using NexusWMS.Application.Common.Mappings;
using NexusWMS.Domain.Enums;
using NexusWMS.Domain.Repositories;

namespace NexusWMS.Application.PickingOrders.Queries.GetOpenPickingOrders;

/// <summary>Handles <see cref="GetOpenPickingOrdersQuery"/>.</summary>
public sealed class GetOpenPickingOrdersQueryHandler(
    IPickingOrderRepository pickingOrderRepository,
    ILogger<GetOpenPickingOrdersQueryHandler> logger)
    : IRequestHandler<GetOpenPickingOrdersQuery, IList<PickingOrderDto>>
{
    /// <inheritdoc/>
    public async Task<IList<PickingOrderDto>> Handle(GetOpenPickingOrdersQuery request, CancellationToken cancellationToken)
    {
        logger.LogDebug("Fetching open picking orders for warehouse {WarehouseId}", request.WarehouseId);

        var pending = await pickingOrderRepository.GetByWarehouseAsync(
            request.WarehouseId, PickingOrderStatus.Pending, cancellationToken);

        var inProgress = await pickingOrderRepository.GetByWarehouseAsync(
            request.WarehouseId, PickingOrderStatus.InProgress, cancellationToken);

        return [.. pending.Concat(inProgress).Select(o => o.ToDto())];
    }
}
