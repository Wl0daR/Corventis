using MediatR;
using Microsoft.Extensions.Logging;
using NexusWMS.Application.Common.DTOs;
using NexusWMS.Application.Common.Mappings;
using NexusWMS.Domain.Enums;
using NexusWMS.Domain.Repositories;

namespace NexusWMS.Application.ReceivingOrders.Queries.GetPendingReceivingOrders;

/// <summary>Handles <see cref="GetPendingReceivingOrdersQuery"/>.</summary>
public sealed class GetPendingReceivingOrdersQueryHandler(
    IReceivingOrderRepository receivingOrderRepository,
    ILogger<GetPendingReceivingOrdersQueryHandler> logger)
    : IRequestHandler<GetPendingReceivingOrdersQuery, IList<ReceivingOrderDto>>
{
    /// <inheritdoc/>
    public async Task<IList<ReceivingOrderDto>> Handle(GetPendingReceivingOrdersQuery request, CancellationToken cancellationToken)
    {
        logger.LogDebug("Fetching pending receiving orders for warehouse {WarehouseId}", request.WarehouseId);

        var pending = await receivingOrderRepository.GetByWarehouseAsync(
            request.WarehouseId, ReceivingOrderStatus.Pending, cancellationToken);

        var inProgress = await receivingOrderRepository.GetByWarehouseAsync(
            request.WarehouseId, ReceivingOrderStatus.InProgress, cancellationToken);

        return [.. pending.Concat(inProgress).Select(o => o.ToDto())];
    }
}
