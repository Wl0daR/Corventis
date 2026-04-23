using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NexusWMS.Application.Common.Behaviours;

namespace NexusWMS.Application;

/// <summary>
/// Extension methods for registering all Application layer services with the DI container.
/// </summary>
public static class ApplicationServiceRegistration
{
    /// <summary>
    /// Registers MediatR handlers, pipeline behaviours, and FluentValidation validators
    /// from the Application assembly.
    /// </summary>
    /// <param name="services">The service collection to configure.</param>
    /// <returns>The same <paramref name="services"/> for chaining.</returns>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        var assembly = typeof(ApplicationServiceRegistration).Assembly;

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(assembly);
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(LoggingBehaviour<,>));
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));
        });

        services.AddValidatorsFromAssembly(assembly);

        return services;
    }
}
