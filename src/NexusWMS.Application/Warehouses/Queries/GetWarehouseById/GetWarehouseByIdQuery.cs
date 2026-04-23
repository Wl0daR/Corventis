using MediatR;
using NexusWMS.Application.Common.DTOs;

namespace NexusWMS.Application.Warehouses.Queries.GetWarehouseById;

/// <summary>Query that returns a single warehouse by its identifier.</summary>
public sealed record GetWarehouseByIdQuery(Guid Id) : IRequest<WarehouseDto>;
