using MediatR;
using Microsoft.Extensions.Logging;
using NexusWMS.Domain.Repositories;
using NexusWMS.Domain.ValueObjects;

namespace NexusWMS.Application.Warehouses.Commands.UpdateWarehouse;

/// <summary>Handles <see cref="UpdateWarehouseCommand"/>.</summary>
public sealed class UpdateWarehouseCommandHandler(
    IWarehouseRepository warehouseRepository,
    IUnitOfWork unitOfWork,
    ILogger<UpdateWarehouseCommandHandler> logger)
    : IRequestHandler<UpdateWarehouseCommand>
{
    /// <inheritdoc/>
    public async Task Handle(UpdateWarehouseCommand request, CancellationToken cancellationToken)
    {
        var warehouse = await warehouseRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Warehouse '{request.Id}' not found.");

        var address = new Address(request.Street, request.City, request.PostalCode, request.Country);
        warehouse.UpdateDetails(request.Name, address);

        warehouseRepository.Update(warehouse);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Updated warehouse {WarehouseId}", request.Id);
    }
}
