using MediatR;

namespace NexusWMS.Application.PickingOrders.Commands.PickItem;

/// <summary>Command that records the picking of a quantity on a specific picking order line.</summary>
public sealed record PickItemCommand(Guid OrderId, Guid LineId, int PickedQty, Guid LocationId) : IRequest;
