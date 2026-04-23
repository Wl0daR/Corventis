using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace NexusWMS.API.Common.Auth;

/// <summary>
/// Generates signed JWT bearer tokens. Uses <see cref="TimeProvider"/> for
/// expiry calculation so tests can substitute a fake clock.
/// </summary>
public sealed class JwtTokenService(IOptions<JwtSettings> options, TimeProvider timeProvider)
{
    private readonly JwtSettings _settings = options.Value;

    /// <summary>
    /// Issues a signed JWT for the given user.
    /// </summary>
    /// <param name="userId">User identifier written into the <c>sub</c> claim.</param>
    /// <param name="email">User email written into the <c>email</c> claim.</param>
    /// <param name="roles">Optional roles written as individual <c>role</c> claims.</param>
    /// <returns>The serialised JWT string.</returns>
    public string GenerateToken(string userId, string email, params IEnumerable<string> roles)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId),
            new(JwtRegisteredClaimNames.Email, email),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        };

        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            notBefore: now,
            expires: now.AddMinutes(_settings.ExpiryMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
