using MediatR;

namespace NexusWMS.Application.ReceivingOrders.Commands.ReceiveItem;

/// <summary>Command that records the receipt of goods for a specific product on a receiving order.</summary>
public sealed record ReceiveItemCommand(Guid OrderId, Guid ProductId, int ReceivedQty) : IRequest;
