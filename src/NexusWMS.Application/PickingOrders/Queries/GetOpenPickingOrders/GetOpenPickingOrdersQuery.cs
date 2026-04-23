using MediatR;
using NexusWMS.Application.Common.DTOs;

namespace NexusWMS.Application.PickingOrders.Queries.GetOpenPickingOrders;

/// <summary>Query that returns all open (Pending + InProgress) picking orders for a warehouse.</summary>
public sealed record GetOpenPickingOrdersQuery(Guid WarehouseId) : IRequest<IList<PickingOrderDto>>;
