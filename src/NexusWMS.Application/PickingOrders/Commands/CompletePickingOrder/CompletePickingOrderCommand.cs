using MediatR;

namespace NexusWMS.Application.PickingOrders.Commands.CompletePickingOrder;

/// <summary>Command that closes a picking order once all lines have been picked.</summary>
public sealed record CompletePickingOrderCommand(Guid OrderId) : IRequest;
