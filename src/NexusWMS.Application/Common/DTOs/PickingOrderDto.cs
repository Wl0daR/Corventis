namespace NexusWMS.Application.Common.DTOs;

/// <summary>Read model for a picking order.</summary>
public sealed record PickingOrderDto(
    Guid Id,
    Guid WarehouseId,
    string ReferenceNumber,
    string Status,
    DateTime CreatedAt,
    IReadOnlyList<PickingOrderLineDto> Lines);

/// <summary>Read model for a single line within a picking order.</summary>
public sealed record PickingOrderLineDto(
    Guid Id,
    Guid ProductId,
    int RequestedQty,
    int PickedQty,
    Guid LocationId,
    bool IsComplete);
