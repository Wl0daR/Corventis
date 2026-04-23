using MediatR;
using NexusWMS.Application.Common.DTOs;

namespace NexusWMS.Application.ReceivingOrders.Queries.GetAllReceivingOrders;

public sealed record GetAllReceivingOrdersQuery : IRequest<IList<ReceivingOrderDto>>;
