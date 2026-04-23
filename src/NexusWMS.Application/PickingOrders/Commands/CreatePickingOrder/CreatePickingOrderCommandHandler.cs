using MediatR;
using Microsoft.Extensions.Logging;
using NexusWMS.Domain.Entities;
using NexusWMS.Domain.Repositories;
using NexusWMS.Domain.ValueObjects;

namespace NexusWMS.Application.PickingOrders.Commands.CreatePickingOrder;

/// <summary>Handles <see cref="CreatePickingOrderCommand"/>.</summary>
public sealed class CreatePickingOrderCommandHandler(
    IPickingOrderRepository pickingOrderRepository,
    IStockItemRepository stockItemRepository,
    IUnitOfWork unitOfWork,
    ILogger<CreatePickingOrderCommandHandler> logger)
    : IRequestHandler<CreatePickingOrderCommand, Guid>
{
    /// <inheritdoc/>
    public async Task<Guid> Handle(CreatePickingOrderCommand request, CancellationToken cancellationToken)
    {
        var orderId = Guid.NewGuid();
        var order = new PickingOrder(orderId, request.WarehouseId, request.ReferenceNumber);

        foreach (var line in request.Lines)
        {
            var qty = new Quantity(line.RequestedQty);

            // Reserve stock at the specified location
            var stockItem = await stockItemRepository.GetByProductAndLocationAsync(
                line.ProductId, line.LocationId, cancellationToken)
                ?? throw new KeyNotFoundException(
                    $"No stock for product '{line.ProductId}' at location '{line.LocationId}'.");

            stockItem.Reserve(line.RequestedQty);
            stockItemRepository.Update(stockItem);

            order.AddLine(new PickingOrderLine(Guid.NewGuid(), orderId, line.ProductId, qty, line.LocationId));
        }

        await pickingOrderRepository.AddAsync(order, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Created picking order {OrderId} ref={Ref}", orderId, request.ReferenceNumber);
        return orderId;
    }
}
