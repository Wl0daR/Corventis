using MediatR;

namespace NexusWMS.Application.ReceivingOrders.Commands.CompleteReceivingOrder;

/// <summary>Command that closes a receiving order after all goods have been received.</summary>
public sealed record CompleteReceivingOrderCommand(Guid OrderId) : IRequest;
