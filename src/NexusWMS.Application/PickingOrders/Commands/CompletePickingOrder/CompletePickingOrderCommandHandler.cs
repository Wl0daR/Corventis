using MediatR;
using Microsoft.Extensions.Logging;
using NexusWMS.Domain.Repositories;

namespace NexusWMS.Application.PickingOrders.Commands.CompletePickingOrder;

/// <summary>Handles <see cref="CompletePickingOrderCommand"/>.</summary>
public sealed class CompletePickingOrderCommandHandler(
    IPickingOrderRepository pickingOrderRepository,
    IUnitOfWork unitOfWork,
    ILogger<CompletePickingOrderCommandHandler> logger)
    : IRequestHandler<CompletePickingOrderCommand>
{
    /// <inheritdoc/>
    public async Task Handle(CompletePickingOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await pickingOrderRepository.GetByIdAsync(request.OrderId, cancellationToken)
            ?? throw new KeyNotFoundException($"Picking order '{request.OrderId}' not found.");

        order.Complete();

        pickingOrderRepository.Update(order);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Completed picking order {OrderId}", request.OrderId);
    }
}
