using Microsoft.Extensions.DependencyInjection;
using NexusWMS.ApiClient.Services;

namespace NexusWMS.ApiClient;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddNexusApiClient(
        this IServiceCollection services,
        string baseUrl)
    {
        services.AddHttpClient("NexusWMS", client =>
            client.BaseAddress = new Uri(baseUrl));

        services.AddScoped<IApiClient, ApiClientService>();
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}
