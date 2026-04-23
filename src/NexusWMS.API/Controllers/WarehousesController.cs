using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexusWMS.Application.Warehouses.Commands.CreateWarehouse;
using NexusWMS.Application.Warehouses.Commands.DeactivateWarehouse;
using NexusWMS.Application.Warehouses.Commands.UpdateWarehouse;
using NexusWMS.Application.Warehouses.Queries.GetAllWarehouses;
using NexusWMS.Application.Warehouses.Queries.GetWarehouseById;

namespace NexusWMS.API.Controllers;

/// <summary>Manages warehouse resources.</summary>
[Authorize]
public sealed class WarehousesController(IMediator mediator) : BaseController(mediator)
{
    /// <summary>Returns a paginated list of all warehouses.</summary>
    /// <param name="pageNumber">Page number (default 1).</param>
    /// <param name="pageSize">Page size (default 20).</param>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await Mediator.Send(new GetAllWarehousesQuery(pageNumber, pageSize), ct);
        return OkResponse(result);
    }

    /// <summary>Returns a single warehouse by its identifier.</summary>
    /// <param name="id">Warehouse GUID.</param>
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct = default)
    {
        var result = await Mediator.Send(new GetWarehouseByIdQuery(id), ct);
        return OkResponse(result);
    }

    /// <summary>Creates a new warehouse.</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateWarehouseCommand command, CancellationToken ct = default)
    {
        var id = await Mediator.Send(command, ct);
        return CreatedResponse(nameof(GetById), new { id }, id);
    }

    /// <summary>Updates an existing warehouse's name and address.</summary>
    /// <param name="id">Warehouse GUID.</param>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateWarehouseCommand command, CancellationToken ct = default)
    {
        await Mediator.Send(command with { Id = id }, ct);
        return OkResponse<object?>(null);
    }

    /// <summary>Deactivates a warehouse.</summary>
    /// <param name="id">Warehouse GUID.</param>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken ct = default)
    {
        await Mediator.Send(new DeactivateWarehouseCommand(id), ct);
        return OkResponse<object?>(null);
    }
}
