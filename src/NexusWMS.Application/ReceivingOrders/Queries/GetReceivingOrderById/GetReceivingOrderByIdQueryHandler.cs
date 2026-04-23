using MediatR;
using Microsoft.Extensions.Logging;
using NexusWMS.Application.Common.DTOs;
using NexusWMS.Application.Common.Mappings;
using NexusWMS.Domain.Repositories;

namespace NexusWMS.Application.ReceivingOrders.Queries.GetReceivingOrderById;

/// <summary>Handles <see cref="GetReceivingOrderByIdQuery"/>.</summary>
public sealed class GetReceivingOrderByIdQueryHandler(
    IReceivingOrderRepository receivingOrderRepository,
    ILogger<GetReceivingOrderByIdQueryHandler> logger)
    : IRequestHandler<GetReceivingOrderByIdQuery, ReceivingOrderDto>
{
    /// <inheritdoc/>
    public async Task<ReceivingOrderDto> Handle(GetReceivingOrderByIdQuery request, CancellationToken cancellationToken)
    {
        logger.LogDebug("Fetching receiving order {OrderId}", request.Id);

        var order = await receivingOrderRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Receiving order '{request.Id}' not found.");

        return order.ToDto();
    }
}
