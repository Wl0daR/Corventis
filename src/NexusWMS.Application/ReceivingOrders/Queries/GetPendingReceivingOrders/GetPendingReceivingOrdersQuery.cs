using MediatR;
using NexusWMS.Application.Common.DTOs;

namespace NexusWMS.Application.ReceivingOrders.Queries.GetPendingReceivingOrders;

/// <summary>Query that returns all pending and in-progress receiving orders for a warehouse.</summary>
public sealed record GetPendingReceivingOrdersQuery(Guid WarehouseId) : IRequest<IList<ReceivingOrderDto>>;
