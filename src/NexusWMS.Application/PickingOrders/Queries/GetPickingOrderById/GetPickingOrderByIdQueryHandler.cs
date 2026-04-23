using MediatR;
using Microsoft.Extensions.Logging;
using NexusWMS.Application.Common.DTOs;
using NexusWMS.Application.Common.Mappings;
using NexusWMS.Domain.Repositories;

namespace NexusWMS.Application.PickingOrders.Queries.GetPickingOrderById;

/// <summary>Handles <see cref="GetPickingOrderByIdQuery"/>.</summary>
public sealed class GetPickingOrderByIdQueryHandler(
    IPickingOrderRepository pickingOrderRepository,
    ILogger<GetPickingOrderByIdQueryHandler> logger)
    : IRequestHandler<GetPickingOrderByIdQuery, PickingOrderDto>
{
    /// <inheritdoc/>
    public async Task<PickingOrderDto> Handle(GetPickingOrderByIdQuery request, CancellationToken cancellationToken)
    {
        logger.LogDebug("Fetching picking order {OrderId}", request.Id);

        var order = await pickingOrderRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Picking order '{request.Id}' not found.");

        return order.ToDto();
    }
}
