using MediatR;
using Microsoft.Extensions.Logging;
using NexusWMS.Domain.Repositories;

namespace NexusWMS.Application.ReceivingOrders.Commands.CompleteReceivingOrder;

/// <summary>Handles <see cref="CompleteReceivingOrderCommand"/>.</summary>
public sealed class CompleteReceivingOrderCommandHandler(
    IReceivingOrderRepository receivingOrderRepository,
    IUnitOfWork unitOfWork,
    ILogger<CompleteReceivingOrderCommandHandler> logger)
    : IRequestHandler<CompleteReceivingOrderCommand>
{
    /// <inheritdoc/>
    public async Task Handle(CompleteReceivingOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await receivingOrderRepository.GetByIdAsync(request.OrderId, cancellationToken)
            ?? throw new KeyNotFoundException($"Receiving order '{request.OrderId}' not found.");

        order.Complete();

        receivingOrderRepository.Update(order);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Completed receiving order {OrderId}", request.OrderId);
    }
}
