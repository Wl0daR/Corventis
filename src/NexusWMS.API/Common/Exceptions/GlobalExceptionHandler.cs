using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using NexusWMS.Domain.Exceptions;

namespace NexusWMS.API.Common.Exceptions;

/// <summary>
/// ASP.NET Core <see cref="IExceptionHandler"/> (introduced .NET 8, refined in .NET 10) that
/// maps well-known exception types to RFC 9457 <see cref="ProblemDetails"/> responses.
/// Registered via <c>services.AddExceptionHandler&lt;GlobalExceptionHandler&gt;()</c>.
/// </summary>
internal sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    : IExceptionHandler
{
    /// <inheritdoc/>
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (status, title, errors) = exception switch
        {
            ValidationException ve => (
                StatusCodes.Status400BadRequest,
                "Validation failed",
                ve.Errors.Select(e => e.ErrorMessage).ToArray()),

            DomainException de => (
                StatusCodes.Status400BadRequest,
                "Business rule violation",
                [de.Message]),

            KeyNotFoundException kne => (
                StatusCodes.Status404NotFound,
                "Resource not found",
                [kne.Message]),

            _ => (
                StatusCodes.Status500InternalServerError,
                "An unexpected error occurred",
                (string[])["An internal server error has occurred."])
        };

        if (status == StatusCodes.Status500InternalServerError)
            logger.LogError(exception, "Unhandled exception for {Method} {Path}",
                httpContext.Request.Method, httpContext.Request.Path);
        else
            logger.LogWarning(exception, "Handled exception ({Type}) for {Method} {Path}",
                exception.GetType().Name, httpContext.Request.Method, httpContext.Request.Path);

        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Type = $"https://httpstatuses.com/{status}",
            Instance = httpContext.Request.Path,
            Extensions = { ["errors"] = errors, ["traceId"] = httpContext.TraceIdentifier }
        };

        httpContext.Response.StatusCode = status;
        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
        return true;
    }
}
