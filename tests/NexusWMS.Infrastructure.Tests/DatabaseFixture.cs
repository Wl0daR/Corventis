using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NexusWMS.Infrastructure.Persistence;
using Testcontainers.PostgreSql;

namespace NexusWMS.Infrastructure.Tests;

public sealed class DatabaseFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:16-alpine")
        .WithDatabase("nexuswms_test")
        .WithUsername("test")
        .WithPassword("test")
        .Build();

    public IServiceProvider CreateServiceProvider()
    {
        var services = new ServiceCollection();
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection([
                new("ConnectionStrings:NexusWms", _container.GetConnectionString())
            ])
            .Build();

        services.AddInfrastructureServices(config);
        return services.BuildServiceProvider();
    }

    public async Task InitializeAsync()
    {
        await _container.StartAsync();
        var sp = CreateServiceProvider();
        using var scope = sp.CreateScope();
        await scope.ServiceProvider.GetRequiredService<NexusWmsDbContext>().Database.MigrateAsync();
    }

    public async Task DisposeAsync() => await _container.DisposeAsync();
}
