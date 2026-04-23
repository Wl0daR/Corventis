using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexusWMS.Application.PickingOrders.Commands.CompletePickingOrder;
using NexusWMS.Application.PickingOrders.Commands.CreatePickingOrder;
using NexusWMS.Application.PickingOrders.Commands.PickItem;
using NexusWMS.Application.PickingOrders.Queries.GetAllPickingOrders;
using NexusWMS.Application.PickingOrders.Queries.GetOpenPickingOrders;
using NexusWMS.Application.PickingOrders.Queries.GetPickingOrderById;

namespace NexusWMS.API.Controllers;

/// <summary>Request body for the pick-item action.</summary>
public sealed record PickItemRequest(Guid LineId, int PickedQty, Guid LocationId);

/// <summary>Manages outbound picking orders.</summary>
[Authorize]
public sealed class PickingOrdersController(IMediator mediator) : BaseController(mediator)
{
    /// <summary>Returns all picking orders.</summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct = default)
    {
        var result = await Mediator.Send(new GetAllPickingOrdersQuery(), ct);
        return OkResponse(result);
    }

    /// <summary>Returns a picking order by its identifier.</summary>
    /// <param name="id">Picking order GUID.</param>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct = default)
    {
        var result = await Mediator.Send(new GetPickingOrderByIdQuery(id), ct);
        return OkResponse(result);
    }

    /// <summary>Returns all open (Pending + InProgress) picking orders for a warehouse.</summary>
    /// <param name="wId">Warehouse GUID.</param>
    [HttpGet("open/{wId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOpen(Guid wId, CancellationToken ct = default)
    {
        var result = await Mediator.Send(new GetOpenPickingOrdersQuery(wId), ct);
        return OkResponse(result);
    }

    /// <summary>Creates a new picking order and reserves stock for each line.</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreatePickingOrderCommand command, CancellationToken ct = default)
    {
        var id = await Mediator.Send(command, ct);
        return CreatedResponse(nameof(GetById), new { id }, id);
    }

    /// <summary>Records picking of a quantity on a specific line.</summary>
    /// <param name="id">Picking order GUID.</param>
    [HttpPost("{id:guid}/pick")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Pick(Guid id, [FromBody] PickItemRequest body, CancellationToken ct = default)
    {
        await Mediator.Send(new PickItemCommand(id, body.LineId, body.PickedQty, body.LocationId), ct);
        return OkResponse<object?>(null);
    }

    /// <summary>Closes a picking order after all lines are complete.</summary>
    /// <param name="id">Picking order GUID.</param>
    [HttpPost("{id:guid}/complete")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Complete(Guid id, CancellationToken ct = default)
    {
        await Mediator.Send(new CompletePickingOrderCommand(id), ct);
        return OkResponse<object?>(null);
    }
}
