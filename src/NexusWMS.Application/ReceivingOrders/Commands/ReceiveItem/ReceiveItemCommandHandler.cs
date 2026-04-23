using MediatR;
using Microsoft.Extensions.Logging;
using NexusWMS.Domain.Repositories;
using NexusWMS.Domain.ValueObjects;

namespace NexusWMS.Application.ReceivingOrders.Commands.ReceiveItem;

/// <summary>Handles <see cref="ReceiveItemCommand"/>.</summary>
public sealed class ReceiveItemCommandHandler(
    IReceivingOrderRepository receivingOrderRepository,
    IUnitOfWork unitOfWork,
    ILogger<ReceiveItemCommandHandler> logger)
    : IRequestHandler<ReceiveItemCommand>
{
    /// <inheritdoc/>
    public async Task Handle(ReceiveItemCommand request, CancellationToken cancellationToken)
    {
        var order = await receivingOrderRepository.GetByIdAsync(request.OrderId, cancellationToken)
            ?? throw new KeyNotFoundException($"Receiving order '{request.OrderId}' not found.");

        var line = order.Lines.FirstOrDefault(l => l.ProductId == request.ProductId)
            ?? throw new KeyNotFoundException($"Product '{request.ProductId}' not found in order '{request.OrderId}'.");

        line.Receive(new Quantity(request.ReceivedQty));

        // Auto-start the order on first receipt if still pending
        if (order.Status == Domain.Enums.ReceivingOrderStatus.Pending)
            order.Start();

        receivingOrderRepository.Update(order);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Received {Qty} units of product {ProductId} on order {OrderId}",
            request.ReceivedQty, request.ProductId, request.OrderId);
    }
}
