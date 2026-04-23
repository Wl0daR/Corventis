using MediatR;
using NexusWMS.Application.Common.DTOs;
using NexusWMS.Application.Common.Mappings;
using NexusWMS.Domain.Repositories;

namespace NexusWMS.Application.PickingOrders.Queries.GetAllPickingOrders;

public sealed class GetAllPickingOrdersQueryHandler(IPickingOrderRepository repo)
    : IRequestHandler<GetAllPickingOrdersQuery, IList<PickingOrderDto>>
{
    public async Task<IList<PickingOrderDto>> Handle(GetAllPickingOrdersQuery request, CancellationToken cancellationToken)
    {
        var orders = await repo.GetAllAsync(cancellationToken);
        return [.. orders.Select(o => o.ToDto())];
    }
}
