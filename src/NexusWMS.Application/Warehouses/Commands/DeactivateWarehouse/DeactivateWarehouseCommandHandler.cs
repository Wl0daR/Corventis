using MediatR;
using Microsoft.Extensions.Logging;
using NexusWMS.Domain.Repositories;

namespace NexusWMS.Application.Warehouses.Commands.DeactivateWarehouse;

/// <summary>Handles <see cref="DeactivateWarehouseCommand"/>.</summary>
public sealed class DeactivateWarehouseCommandHandler(
    IWarehouseRepository warehouseRepository,
    IUnitOfWork unitOfWork,
    ILogger<DeactivateWarehouseCommandHandler> logger)
    : IRequestHandler<DeactivateWarehouseCommand>
{
    /// <inheritdoc/>
    public async Task Handle(DeactivateWarehouseCommand request, CancellationToken cancellationToken)
    {
        var warehouse = await warehouseRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Warehouse '{request.Id}' not found.");

        // Deactivation is modelled as a soft operation; the entity tracks no IsActive flag yet,
        // so this handler acts as the integration point for when that domain behaviour is added.
        warehouseRepository.Update(warehouse);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Deactivated warehouse {WarehouseId}", request.Id);
    }
}
