namespace NexusWMS.API.Common.Auth;

/// <summary>Strongly-typed binding of the <c>Jwt</c> section in appsettings.</summary>
public sealed class JwtSettings
{
    /// <summary>Gets the signing secret (min 32 chars recommended).</summary>
    public string Secret { get; init; } = string.Empty;

    /// <summary>Gets the token issuer.</summary>
    public string Issuer { get; init; } = string.Empty;

    /// <summary>Gets the token audience.</summary>
    public string Audience { get; init; } = string.Empty;

    /// <summary>Gets the token lifetime in minutes (default 60).</summary>
    public int ExpiryMinutes { get; init; } = 60;
}
