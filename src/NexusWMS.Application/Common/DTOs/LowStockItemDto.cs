namespace NexusWMS.Application.Common.DTOs;

/// <summary>Read model returned by the low-stock report, including product details alongside quantities.</summary>
public sealed record LowStockItemDto(
    Guid StockItemId,
    Guid ProductId,
    string ProductName,
    string SKU,
    Guid LocationId,
    int Quantity,
    int ReservedQuantity,
    int AvailableQuantity);
