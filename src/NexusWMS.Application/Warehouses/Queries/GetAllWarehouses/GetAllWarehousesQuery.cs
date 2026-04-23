using MediatR;
using NexusWMS.Application.Common.DTOs;

namespace NexusWMS.Application.Warehouses.Queries.GetAllWarehouses;

/// <summary>Query that returns a paginated list of all warehouses.</summary>
public sealed record GetAllWarehousesQuery(int PageNumber = 1, int PageSize = 20)
    : IRequest<PagedResult<WarehouseDto>>;
