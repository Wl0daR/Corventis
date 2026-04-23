namespace NexusWMS.Application.Common.DTOs;

/// <summary>Read model for a receiving order.</summary>
public sealed record ReceivingOrderDto(
    Guid Id,
    Guid WarehouseId,
    Guid SupplierId,
    string Status,
    DateTime ExpectedAt,
    DateTime? ReceivedAt,
    IReadOnlyList<ReceivingOrderLineDto> Lines);

/// <summary>Read model for a single line within a receiving order.</summary>
public sealed record ReceivingOrderLineDto(
    Guid Id,
    Guid ProductId,
    int ExpectedQty,
    int ReceivedQty,
    bool IsComplete);
