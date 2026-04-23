using MediatR;

namespace NexusWMS.Application.PickingOrders.Commands.CreatePickingOrder;

/// <summary>Line item used when creating a picking order.</summary>
public sealed record CreatePickingOrderLineDto(Guid ProductId, int RequestedQty, Guid LocationId);

/// <summary>Command that creates a new picking order and returns its identifier.</summary>
public sealed record CreatePickingOrderCommand(
    Guid WarehouseId,
    string ReferenceNumber,
    IReadOnlyList<CreatePickingOrderLineDto> Lines) : IRequest<Guid>;
