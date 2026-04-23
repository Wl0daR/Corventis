using MediatR;
using NexusWMS.Application.Common.DTOs;

namespace NexusWMS.Application.PickingOrders.Queries.GetPickingOrderById;

/// <summary>Query that returns a picking order by its identifier.</summary>
public sealed record GetPickingOrderByIdQuery(Guid Id) : IRequest<PickingOrderDto>;
