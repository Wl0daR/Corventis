using Microsoft.AspNetCore.Identity;
using NexusWMS.Infrastructure.Persistence;

namespace NexusWMS.API.Extensions;

/// <summary>Registers ASP.NET Core Identity with EF Core stores.</summary>
internal static class IdentityExtensions
{
    public static IServiceCollection AddIdentityServices(this IServiceCollection services)
    {
        services.AddIdentity<AppUser, IdentityRole>(options =>
        {
            options.Password.RequiredLength = 8;
            options.Password.RequireDigit = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = false;
            options.User.RequireUniqueEmail = true;
            options.SignIn.RequireConfirmedEmail = false;
        })
        .AddEntityFrameworkStores<NexusWmsDbContext>()
        .AddDefaultTokenProviders();

        return services;
    }
}
