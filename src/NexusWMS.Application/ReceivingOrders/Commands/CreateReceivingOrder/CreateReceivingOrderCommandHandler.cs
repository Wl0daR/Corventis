using MediatR;
using Microsoft.Extensions.Logging;
using NexusWMS.Domain.Entities;
using NexusWMS.Domain.Repositories;
using NexusWMS.Domain.ValueObjects;

namespace NexusWMS.Application.ReceivingOrders.Commands.CreateReceivingOrder;

/// <summary>Handles <see cref="CreateReceivingOrderCommand"/>.</summary>
public sealed class CreateReceivingOrderCommandHandler(
    IReceivingOrderRepository receivingOrderRepository,
    IUnitOfWork unitOfWork,
    ILogger<CreateReceivingOrderCommandHandler> logger)
    : IRequestHandler<CreateReceivingOrderCommand, Guid>
{
    /// <inheritdoc/>
    public async Task<Guid> Handle(CreateReceivingOrderCommand request, CancellationToken cancellationToken)
    {
        var orderId = Guid.NewGuid();
        var order = new ReceivingOrder(orderId, request.WarehouseId, request.SupplierId, request.ExpectedAt);

        foreach (var line in request.Lines)
        {
            var orderLine = new ReceivingOrderLine(
                Guid.NewGuid(), orderId, line.ProductId, new Quantity(line.ExpectedQty));
            order.AddLine(orderLine);
        }

        await receivingOrderRepository.AddAsync(order, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Created receiving order {OrderId} for warehouse {WarehouseId}", orderId, request.WarehouseId);
        return orderId;
    }
}
