using MediatR;

namespace NexusWMS.Application.ReceivingOrders.Commands.CreateReceivingOrder;

/// <summary>Line item used when creating a receiving order.</summary>
public sealed record CreateReceivingOrderLineDto(Guid ProductId, int ExpectedQty);

/// <summary>Command that creates a new receiving order and returns its identifier.</summary>
public sealed record CreateReceivingOrderCommand(
    Guid WarehouseId,
    Guid SupplierId,
    DateTime ExpectedAt,
    IReadOnlyList<CreateReceivingOrderLineDto> Lines) : IRequest<Guid>;
