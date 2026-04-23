using MediatR;
using NexusWMS.Application.Common.DTOs;
using NexusWMS.Application.Common.Mappings;
using NexusWMS.Domain.Repositories;

namespace NexusWMS.Application.ReceivingOrders.Queries.GetAllReceivingOrders;

public sealed class GetAllReceivingOrdersQueryHandler(IReceivingOrderRepository repo)
    : IRequestHandler<GetAllReceivingOrdersQuery, IList<ReceivingOrderDto>>
{
    public async Task<IList<ReceivingOrderDto>> Handle(GetAllReceivingOrdersQuery request, CancellationToken cancellationToken)
    {
        var orders = await repo.GetAllAsync(cancellationToken);
        return [.. orders.Select(o => o.ToDto())];
    }
}
