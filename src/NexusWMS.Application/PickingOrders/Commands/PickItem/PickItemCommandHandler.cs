using MediatR;
using Microsoft.Extensions.Logging;
using NexusWMS.Domain.Enums;
using NexusWMS.Domain.Repositories;
using NexusWMS.Domain.ValueObjects;

namespace NexusWMS.Application.PickingOrders.Commands.PickItem;

/// <summary>Handles <see cref="PickItemCommand"/>.</summary>
public sealed class PickItemCommandHandler(
    IPickingOrderRepository pickingOrderRepository,
    IStockItemRepository stockItemRepository,
    IUnitOfWork unitOfWork,
    ILogger<PickItemCommandHandler> logger)
    : IRequestHandler<PickItemCommand>
{
    /// <inheritdoc/>
    public async Task Handle(PickItemCommand request, CancellationToken cancellationToken)
    {
        var order = await pickingOrderRepository.GetByIdAsync(request.OrderId, cancellationToken)
            ?? throw new KeyNotFoundException($"Picking order '{request.OrderId}' not found.");

        // Auto-start on first pick
        if (order.Status == PickingOrderStatus.Pending)
            order.Start();

        var line = order.Lines.FirstOrDefault(l => l.Id == request.LineId)
            ?? throw new KeyNotFoundException($"Line '{request.LineId}' not found in order '{request.OrderId}'.");

        line.Pick(new Quantity(request.PickedQty));

        var stockItem = await stockItemRepository.GetByProductAndLocationAsync(
            line.ProductId, request.LocationId, cancellationToken)
            ?? throw new KeyNotFoundException(
                $"No stock for product '{line.ProductId}' at location '{request.LocationId}'.");

        stockItem.Pick(request.PickedQty);
        stockItemRepository.Update(stockItem);

        pickingOrderRepository.Update(order);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Picked {Qty} of product {ProductId} on order {OrderId} line {LineId}",
            request.PickedQty, line.ProductId, request.OrderId, request.LineId);
    }
}
