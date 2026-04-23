using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexusWMS.Application.Stock.Queries.GetLowStockReport;
using NexusWMS.Application.Stock.Queries.GetStockByProduct;
using NexusWMS.Application.Stock.Queries.GetStockByWarehouse;

namespace NexusWMS.API.Controllers;

/// <summary>Provides read-only stock level information.</summary>
[Authorize]
public sealed class StockController(IMediator mediator) : BaseController(mediator)
{
    /// <summary>Returns all stock items in a warehouse.</summary>
    /// <param name="id">Warehouse GUID.</param>
    [HttpGet("warehouse/{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByWarehouse(Guid id, CancellationToken ct = default)
    {
        var result = await Mediator.Send(new GetStockByWarehouseQuery(id), ct);
        return OkResponse(result);
    }

    /// <summary>Returns all stock items for a product across all locations.</summary>
    /// <param name="id">Product GUID.</param>
    [HttpGet("product/{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByProduct(Guid id, CancellationToken ct = default)
    {
        var result = await Mediator.Send(new GetStockByProductQuery(id), ct);
        return OkResponse(result);
    }

    /// <summary>Returns items in a warehouse whose available quantity is at or below the threshold.</summary>
    /// <param name="id">Warehouse GUID.</param>
    /// <param name="threshold">Maximum available quantity to include in the report (default 10).</param>
    [HttpGet("warehouse/{id:guid}/low")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetLowStock(Guid id, [FromQuery] int threshold = 10, CancellationToken ct = default)
    {
        var result = await Mediator.Send(new GetLowStockReportQuery(id, threshold), ct);
        return OkResponse(result);
    }
}
