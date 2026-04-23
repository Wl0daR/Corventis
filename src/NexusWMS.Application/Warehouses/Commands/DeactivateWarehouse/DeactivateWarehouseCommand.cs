using MediatR;

namespace NexusWMS.Application.Warehouses.Commands.DeactivateWarehouse;

/// <summary>Command that deactivates a warehouse, preventing further stock operations against it.</summary>
public sealed record DeactivateWarehouseCommand(Guid Id) : IRequest;
