using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using NexusWMS.API.Common.Responses;

namespace NexusWMS.API.Controllers;

/// <summary>
/// Base class for all API controllers. Provides a pre-resolved <see cref="Mediator"/>
/// instance and typed result helpers so individual controllers stay free of boilerplate.
/// </summary>
[ApiController]
[ApiVersion(1)]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public abstract class BaseController(IMediator mediator) : ControllerBase
{
    /// <summary>Gets the MediatR mediator for dispatching commands and queries.</summary>
    protected IMediator Mediator { get; } = mediator;

    /// <summary>Returns 200 OK wrapped in <see cref="ApiResponse{T}"/>.</summary>
    protected OkObjectResult OkResponse<T>(T data) =>
        Ok(ApiResponse<T>.Ok(data));

    /// <summary>Returns 201 Created with a location header, wrapped in <see cref="ApiResponse{T}"/>.</summary>
    protected CreatedAtActionResult CreatedResponse<T>(string actionName, object routeValues, T data) =>
        CreatedAtAction(actionName, routeValues, ApiResponse<T>.Ok(data));
}
