using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexusWMS.Application.ReceivingOrders.Commands.CompleteReceivingOrder;
using NexusWMS.Application.ReceivingOrders.Commands.CreateReceivingOrder;
using NexusWMS.Application.ReceivingOrders.Commands.ReceiveItem;
using NexusWMS.Application.ReceivingOrders.Queries.GetAllReceivingOrders;
using NexusWMS.Application.ReceivingOrders.Queries.GetPendingReceivingOrders;
using NexusWMS.Application.ReceivingOrders.Queries.GetReceivingOrderById;

namespace NexusWMS.API.Controllers;

/// <summary>Request body for the receive-item action.</summary>
public sealed record ReceiveItemRequest(Guid ProductId, int ReceivedQty);

/// <summary>Manages inbound goods receiving orders.</summary>
[Authorize]
public sealed class ReceivingOrdersController(IMediator mediator) : BaseController(mediator)
{
    /// <summary>Returns all receiving orders.</summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct = default)
    {
        var result = await Mediator.Send(new GetAllReceivingOrdersQuery(), ct);
        return OkResponse(result);
    }

    /// <summary>Returns a receiving order by its identifier.</summary>
    /// <param name="id">Receiving order GUID.</param>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct = default)
    {
        var result = await Mediator.Send(new GetReceivingOrderByIdQuery(id), ct);
        return OkResponse(result);
    }

    /// <summary>Returns all pending and in-progress receiving orders for a warehouse.</summary>
    /// <param name="wId">Warehouse GUID.</param>
    [HttpGet("pending/{wId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPending(Guid wId, CancellationToken ct = default)
    {
        var result = await Mediator.Send(new GetPendingReceivingOrdersQuery(wId), ct);
        return OkResponse(result);
    }

    /// <summary>Creates a new receiving order.</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateReceivingOrderCommand command, CancellationToken ct = default)
    {
        var id = await Mediator.Send(command, ct);
        return CreatedResponse(nameof(GetById), new { id }, id);
    }

    /// <summary>Records the receipt of goods on a specific product line.</summary>
    /// <param name="id">Receiving order GUID.</param>
    [HttpPost("{id:guid}/receive")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ReceiveItem(Guid id, [FromBody] ReceiveItemRequest body, CancellationToken ct = default)
    {
        await Mediator.Send(new ReceiveItemCommand(id, body.ProductId, body.ReceivedQty), ct);
        return OkResponse<object?>(null);
    }

    /// <summary>Closes a receiving order after all goods have been received.</summary>
    /// <param name="id">Receiving order GUID.</param>
    [HttpPost("{id:guid}/complete")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Complete(Guid id, CancellationToken ct = default)
    {
        await Mediator.Send(new CompleteReceivingOrderCommand(id), ct);
        return OkResponse<object?>(null);
    }
}
