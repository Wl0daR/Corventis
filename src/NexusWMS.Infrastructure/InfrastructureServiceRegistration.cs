using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NexusWMS.Domain.Repositories;
using NexusWMS.Infrastructure.Persistence;
using NexusWMS.Infrastructure.Persistence.Interceptors;
using NexusWMS.Infrastructure.Persistence.Repositories;
using NexusWMS.Infrastructure.Persistence.Seeders;

namespace NexusWMS.Infrastructure;

/// <summary>
/// Extension methods for registering all Infrastructure layer services with the DI container.
/// </summary>
public static class InfrastructureServiceRegistration
{
    /// <summary>
    /// Registers <see cref="NexusWmsDbContext"/>, repositories, <see cref="IUnitOfWork"/>,
    /// <see cref="DatabaseSeeder"/>, and the <see cref="AuditableEntityInterceptor"/> using
    /// <see cref="TimeProvider.System"/>.
    /// </summary>
    /// <param name="services">The service collection to configure.</param>
    /// <param name="configuration">The application configuration (expects <c>ConnectionStrings:NexusWms</c>).</param>
    /// <returns>The same <paramref name="services"/> for chaining.</returns>
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // TimeProvider — use System clock; tests can substitute a fake
        services.AddSingleton(TimeProvider.System);

        // Audit interceptor requires TimeProvider, so register as singleton and pull from DI
        services.AddSingleton<AuditableEntityInterceptor>();

        services.AddDbContext<NexusWmsDbContext>((sp, options) =>
        {
            var connectionString = configuration.GetConnectionString("NexusWms")
                ?? throw new InvalidOperationException("Connection string 'NexusWms' is not configured.");

            options.UseNpgsql(connectionString, npgsql =>
            {
                npgsql.MigrationsAssembly(typeof(NexusWmsDbContext).Assembly.FullName);
                npgsql.EnableRetryOnFailure(maxRetryCount: 3);
            });

            options.AddInterceptors(sp.GetRequiredService<AuditableEntityInterceptor>());

#if DEBUG
            options.EnableSensitiveDataLogging();
            options.EnableDetailedErrors();
#endif
        });

        // Repositories
        services.AddScoped<IWarehouseRepository, WarehouseRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IStockItemRepository, StockItemRepository>();
        services.AddScoped<IReceivingOrderRepository, ReceivingOrderRepository>();
        services.AddScoped<IPickingOrderRepository, PickingOrderRepository>();

        // Unit of Work
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Database seeder
        services.AddScoped<DatabaseSeeder>();

        return services;
    }
}
