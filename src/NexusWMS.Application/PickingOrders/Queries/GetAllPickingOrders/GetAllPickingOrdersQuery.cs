using MediatR;
using NexusWMS.Application.Common.DTOs;

namespace NexusWMS.Application.PickingOrders.Queries.GetAllPickingOrders;

public sealed record GetAllPickingOrdersQuery : IRequest<IList<PickingOrderDto>>;
