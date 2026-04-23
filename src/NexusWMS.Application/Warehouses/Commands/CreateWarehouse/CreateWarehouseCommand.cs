using MediatR;

namespace NexusWMS.Application.Warehouses.Commands.CreateWarehouse;

/// <summary>Command that creates a new warehouse and returns its generated identifier.</summary>
public sealed record CreateWarehouseCommand(
    string Name,
    string Street,
    string City,
    string PostalCode,
    string Country,
    decimal Capacity) : IRequest<Guid>;
