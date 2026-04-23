using MediatR;
using NexusWMS.Application.Common.DTOs;

namespace NexusWMS.Application.ReceivingOrders.Queries.GetReceivingOrderById;

/// <summary>Query that returns a receiving order by its identifier.</summary>
public sealed record GetReceivingOrderByIdQuery(Guid Id) : IRequest<ReceivingOrderDto>;
