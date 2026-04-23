using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexusWMS.Application.Products.Commands.CreateProduct;
using NexusWMS.Application.Products.Commands.UpdateProduct;
using NexusWMS.Application.Products.Queries.GetProductById;
using NexusWMS.Application.Products.Queries.GetProductBySku;
using NexusWMS.Application.Products.Queries.SearchProducts;

namespace NexusWMS.API.Controllers;

/// <summary>Manages product catalogue resources.</summary>
[Authorize]
public sealed class ProductsController(IMediator mediator) : BaseController(mediator)
{
    /// <summary>Searches products by optional term and/or category with pagination.</summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Search(
        [FromQuery] string? searchTerm,
        [FromQuery] string? category,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await Mediator.Send(new SearchProductsQuery(searchTerm, category, pageNumber, pageSize), ct);
        return OkResponse(result);
    }

    /// <summary>Returns a product by its identifier.</summary>
    /// <param name="id">Product GUID.</param>
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct = default)
    {
        var result = await Mediator.Send(new GetProductByIdQuery(id), ct);
        return OkResponse(result);
    }

    /// <summary>Returns a product by its SKU.</summary>
    /// <param name="sku">Stock Keeping Unit string (e.g. ELEC-LAPTOP-001).</param>
    [HttpGet("sku/{sku}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBySku(string sku, CancellationToken ct = default)
    {
        var result = await Mediator.Send(new GetProductBySkuQuery(sku), ct);
        return OkResponse(result);
    }

    /// <summary>Creates a new product in the catalogue.</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateProductCommand command, CancellationToken ct = default)
    {
        var id = await Mediator.Send(command, ct);
        return CreatedResponse(nameof(GetById), new { id }, id);
    }

    /// <summary>Updates mutable attributes of a product.</summary>
    /// <param name="id">Product GUID.</param>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductCommand command, CancellationToken ct = default)
    {
        await Mediator.Send(command with { Id = id }, ct);
        return OkResponse<object?>(null);
    }
}
