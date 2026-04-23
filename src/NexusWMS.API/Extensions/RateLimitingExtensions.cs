using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace NexusWMS.API.Extensions;

/// <summary>
/// Configures built-in ASP.NET Core rate-limiting policies.
/// Uses the <c>Microsoft.AspNetCore.RateLimiting</c> middleware (no extra packages required).
/// </summary>
internal static class RateLimitingExtensions
{
    internal const string DefaultPolicy = "default";
    internal const string AuthPolicy = "auth";

    /// <summary>Adds rate-limiting policies for general use and the auth endpoints.</summary>
    public static IServiceCollection AddApiRateLimiting(this IServiceCollection services)
    {
        services.AddRateLimiter(opts =>
        {
            opts.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            // General API — 100 requests / minute per IP
            opts.AddFixedWindowLimiter(DefaultPolicy, limiter =>
            {
                limiter.PermitLimit = 100;
                limiter.Window = TimeSpan.FromMinutes(1);
                limiter.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                limiter.QueueLimit = 10;
            });

            // Auth endpoints — stricter: 10 requests / minute per IP
            opts.AddFixedWindowLimiter(AuthPolicy, limiter =>
            {
                limiter.PermitLimit = 10;
                limiter.Window = TimeSpan.FromMinutes(1);
                limiter.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                limiter.QueueLimit = 2;
            });
        });

        return services;
    }
}
