using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Corventis.SharedKernel.Primitives;

/// <summary>
/// Kontrakt każdego modułu biznesowego Corventis.
/// Implementacja pozwala na dynamiczne ładowanie modułów w zależności od licencji.
/// </summary>
public interface IModule
{
    string ModuleName { get; }
    string Version { get; }
    void RegisterServices(IServiceCollection services, IConfiguration configuration);
    void MapEndpoints(IEndpointRouteBuilder app);
}
