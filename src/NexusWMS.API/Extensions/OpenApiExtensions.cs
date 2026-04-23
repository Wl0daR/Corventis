using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi;

namespace NexusWMS.API.Extensions;

/// <summary>
/// Configures built-in .NET 10 OpenAPI document generation.
/// Uses the Microsoft.OpenApi 2.x API — types live directly in the
/// <c>Microsoft.OpenApi</c> namespace (the <c>.Models</c> sub-namespace was removed in v2).
/// </summary>
internal static class OpenApiExtensions
{
    /// <summary>Adds an OpenAPI v1 document with JWT Bearer security scheme.</summary>
    public static IServiceCollection AddOpenApiWithJwt(this IServiceCollection services)
    {
        services.AddOpenApi("v1", options =>
        {
            options.AddDocumentTransformer((document, _, _) =>
            {
                document.Info ??= new OpenApiInfo();
                document.Info.Title = "NexusWMS API";
                document.Info.Version = "v1";
                document.Info.Description = "Warehouse Management System REST API";

                // Register JWT Bearer security scheme in the components section
                document.Components ??= new OpenApiComponents();
                if (document.Components.SecuritySchemes is null)
                    document.Components.SecuritySchemes =
                        new Dictionary<string, IOpenApiSecurityScheme>();

                document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = JwtBearerDefaults.AuthenticationScheme,
                    BearerFormat = "JWT",
                    Description = "Enter your JWT token (without 'Bearer ' prefix)."
                };

                // Apply globally — all operations require auth unless explicitly opted out
                var bearerRef = new OpenApiSecuritySchemeReference("Bearer", document);
                document.Security ??= [];
                document.Security.Add(new OpenApiSecurityRequirement { [bearerRef] = [] });

                return Task.CompletedTask;
            });
        });

        return services;
    }
}
