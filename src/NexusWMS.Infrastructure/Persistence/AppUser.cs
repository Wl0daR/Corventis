using Microsoft.AspNetCore.Identity;

namespace NexusWMS.Infrastructure.Persistence;

/// <summary>
/// Application user — extends IdentityUser with a display name.
/// Stored in the AspNetUsers table managed by ASP.NET Core Identity.
/// </summary>
public sealed class AppUser : IdentityUser
{
    /// <summary>Gets or sets the user's display name shown in the UI.</summary>
    public string DisplayName { get; set; } = string.Empty;
}
