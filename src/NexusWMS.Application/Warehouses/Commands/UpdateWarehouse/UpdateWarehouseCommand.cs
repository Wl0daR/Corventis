using MediatR;

namespace NexusWMS.Application.Warehouses.Commands.UpdateWarehouse;

/// <summary>Command that updates the name and address of an existing warehouse.</summary>
public sealed record UpdateWarehouseCommand(
    Guid Id,
    string Name,
    string Street,
    string City,
    string PostalCode,
    string Country) : IRequest;
