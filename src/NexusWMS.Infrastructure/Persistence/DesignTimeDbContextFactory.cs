using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace NexusWMS.Infrastructure.Persistence;

/// <summary>
/// Design-time factory used by EF Core tools (migrations, scaffolding) when the
/// startup project cannot be resolved at tool time.
/// </summary>
internal sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<NexusWmsDbContext>
{
    /// <inheritdoc/>
    public NexusWmsDbContext CreateDbContext(string[] args)
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "..", "NexusWMS.API"))
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = config.GetConnectionString("NexusWms")
            ?? "Host=localhost;Port=5432;Database=nexuswms;Username=postgres;Password=postgres";

        var optionsBuilder = new DbContextOptionsBuilder<NexusWmsDbContext>();
        optionsBuilder.UseNpgsql(connectionString, npgsql =>
            npgsql.MigrationsAssembly(typeof(NexusWmsDbContext).Assembly.FullName));

        return new NexusWmsDbContext(optionsBuilder.Options);
    }
}
