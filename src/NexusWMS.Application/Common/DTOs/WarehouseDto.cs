namespace NexusWMS.Application.Common.DTOs;

/// <summary>Read model for a warehouse.</summary>
public sealed record WarehouseDto(
    Guid Id,
    string Name,
    string Street,
    string City,
    string PostalCode,
    string Country,
    decimal Capacity,
    DateTime CreatedAt);
