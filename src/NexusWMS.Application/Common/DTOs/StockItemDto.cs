namespace NexusWMS.Application.Common.DTOs;

/// <summary>Read model for a stock item at a specific location.</summary>
public sealed record StockItemDto(
    Guid Id,
    Guid ProductId,
    Guid LocationId,
    int Quantity,
    int ReservedQuantity,
    int AvailableQuantity,
    DateTime LastUpdated);
