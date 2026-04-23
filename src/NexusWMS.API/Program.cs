using Asp.Versioning;
using Microsoft.AspNetCore.RateLimiting;
using NexusWMS.API.Common.Exceptions;
using NexusWMS.API.Extensions;
using NexusWMS.Application;
using NexusWMS.Infrastructure;
using NexusWMS.Infrastructure.Persistence.Seeders;
using Scalar.AspNetCore;
using Serilog;

// ─── Bootstrap logger (catches startup failures) ───────────────────────────
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    // ── Serilog ────────────────────────────────────────────────────────────
    builder.Host.UseSerilog((ctx, services, cfg) =>
        cfg.ReadFrom.Configuration(ctx.Configuration)
           .ReadFrom.Services(services)
           .Enrich.FromLogContext());

    // ── Application + Infrastructure ──────────────────────────────────────
    builder.Services.AddApplicationServices();
    builder.Services.AddInfrastructureServices(builder.Configuration);

    // ── Controllers ───────────────────────────────────────────────────────
    builder.Services.AddControllers();

    // ── API Versioning ─────────────────────────────────────────────────────
    builder.Services.AddApiVersioning(options =>
    {
        options.DefaultApiVersion = new ApiVersion(1);
        options.AssumeDefaultVersionWhenUnspecified = true;
        options.ReportApiVersions = true;
        options.ApiVersionReader = ApiVersionReader.Combine(
            new UrlSegmentApiVersionReader(),
            new HeaderApiVersionReader("X-Api-Version"));
    })
    .AddMvc();

    // ── OpenAPI (built-in .NET 10) + Scalar UI ────────────────────────────
    builder.Services.AddOpenApiWithJwt();

    // ── Identity (must come before JWT so JWT can override default scheme) ──
    builder.Services.AddIdentityServices();

    // ── Authentication & Authorization ────────────────────────────────────
    builder.Services.AddJwtAuthentication(builder.Configuration);

    // ── Problem Details (RFC 9457) ─────────────────────────────────────────
    builder.Services.AddProblemDetails();
    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

    // ── Rate Limiting (built-in) ──────────────────────────────────────────
    builder.Services.AddApiRateLimiting();

    // ── CORS ───────────────────────────────────────────────────────────────
    var allowedOrigins = builder.Configuration
        .GetSection("Cors:AllowedOrigins")
        .Get<string[]>() ?? [];

    builder.Services.AddCors(opts =>
        opts.AddPolicy("WebClients", policy =>
            policy.WithOrigins(allowedOrigins)
                  .AllowAnyMethod()
                  .AllowAnyHeader()
                  .AllowCredentials()));

    // ── Health Checks (built-in) ──────────────────────────────────────────
    builder.Services.AddHealthChecks();

    // ── HttpContext accessor ───────────────────────────────────────────────
    builder.Services.AddHttpContextAccessor();

    // ═══════════════════════════════════════════════════════════════════════
    var app = builder.Build();
    // ═══════════════════════════════════════════════════════════════════════

    // ── Migrations + Seed ─────────────────────────────────────────────────
    using (var scope = app.Services.CreateScope())
    {
        var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
        await seeder.SeedAsync();
    }

    // ── Exception handling (must be first in pipeline) ────────────────────
    app.UseExceptionHandler();

    // ── Serilog request logging ───────────────────────────────────────────
    app.UseSerilogRequestLogging(opts =>
    {
        opts.MessageTemplate = "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000}ms";
    });

    // ── OpenAPI document + Scalar UI ─────────────────────────────────────
    app.MapOpenApi();

    if (app.Environment.IsDevelopment())
    {
        app.MapScalarApiReference(opts =>
        {
            opts.Title = "NexusWMS API";
            opts.Theme = ScalarTheme.DeepSpace;
            opts.DefaultHttpClient = new(ScalarTarget.CSharp, ScalarClient.HttpClient);
        });
    }

    // ── Security + routing middleware ─────────────────────────────────────
    app.UseHttpsRedirection();
    app.UseCors("WebClients");
    app.UseRateLimiter();
    app.UseAuthentication();
    app.UseAuthorization();

    // ── Endpoints ─────────────────────────────────────────────────────────
    app.MapControllers().RequireRateLimiting(RateLimitingExtensions.DefaultPolicy);
    app.MapHealthChecks("/health");

    app.Run();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}

// Expose Program for WebApplicationFactory in integration tests
public partial class Program { }
