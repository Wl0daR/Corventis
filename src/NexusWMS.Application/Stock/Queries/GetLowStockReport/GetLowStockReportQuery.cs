using MediatR;
using NexusWMS.Application.Common.DTOs;

namespace NexusWMS.Application.Stock.Queries.GetLowStockReport;

/// <summary>
/// Query that returns all stock items in a warehouse where available quantity
/// falls at or below <see cref="Threshold"/>.
/// </summary>
public sealed record GetLowStockReportQuery(Guid WarehouseId, int Threshold) : IRequest<IList<LowStockItemDto>>;
