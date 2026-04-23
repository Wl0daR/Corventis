using MediatR;
using Microsoft.Extensions.Logging;
using NexusWMS.Domain.Entities;
using NexusWMS.Domain.Repositories;
using NexusWMS.Domain.ValueObjects;

namespace NexusWMS.Application.Warehouses.Commands.CreateWarehouse;

/// <summary>Handles <see cref="CreateWarehouseCommand"/>.</summary>
public sealed class CreateWarehouseCommandHandler(
    IWarehouseRepository warehouseRepository,
    IUnitOfWork unitOfWork,
    ILogger<CreateWarehouseCommandHandler> logger)
    : IRequestHandler<CreateWarehouseCommand, Guid>
{
    /// <inheritdoc/>
    public async Task<Guid> Handle(CreateWarehouseCommand request, CancellationToken cancellationToken)
    {
        var id = Guid.NewGuid();
        var address = new Address(request.Street, request.City, request.PostalCode, request.Country);
        var warehouse = new Warehouse(id, request.Name, address, request.Capacity);

        await warehouseRepository.AddAsync(warehouse, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Created warehouse {WarehouseId} '{Name}'", id, request.Name);
        return id;
    }
}
