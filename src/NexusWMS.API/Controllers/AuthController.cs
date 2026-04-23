using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NexusWMS.API.Common.Auth;
using NexusWMS.API.Common.Responses;
using NexusWMS.Infrastructure.Persistence;

namespace NexusWMS.API.Controllers;

/// <summary>Request body for the login endpoint.</summary>
public sealed record LoginRequest(string Email, string Password);

/// <summary>Request body for the register endpoint.</summary>
public sealed record RegisterRequest(string Email, string Password, string DisplayName);

/// <summary>Issued JWT response.</summary>
public sealed record TokenResponse(string AccessToken, DateTime ExpiresAt);

/// <summary>
/// Authentication controller backed by ASP.NET Core Identity + PostgreSQL.
/// Users and hashed passwords are stored in the AspNetUsers table.
/// </summary>
public sealed class AuthController(
    IMediator mediator,
    JwtTokenService tokenService,
    UserManager<AppUser> userManager) : BaseController(mediator)
{
    /// <summary>Authenticates a user and returns a JWT bearer token.</summary>
    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiResponse<TokenResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is null || !await userManager.CheckPasswordAsync(user, request.Password))
            return Unauthorized(ApiResponse<object?>.Fail("Invalid email or password."));

        var roles = await userManager.GetRolesAsync(user);
        var token = tokenService.GenerateToken(user.Id, user.Email!, roles);
        var expiresAt = DateTime.UtcNow.AddMinutes(60);

        return OkResponse(new TokenResponse(token, expiresAt));
    }

    /// <summary>Registers a new user account.</summary>
    [AllowAnonymous]
    [HttpPost("register")]
    [ProducesResponseType(typeof(ApiResponse<object?>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var existing = await userManager.FindByEmailAsync(request.Email);
        if (existing is not null)
            return BadRequest(ApiResponse<object?>.Fail("Email is already registered."));

        var user = new AppUser
        {
            UserName    = request.Email,
            Email       = request.Email,
            DisplayName = request.DisplayName,
        };

        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            return BadRequest(ApiResponse<object?>.Fail(result.Errors.Select(e => e.Description)));

        return OkResponse<object?>(null);
    }

    /// <summary>Returns the profile of the currently authenticated user.</summary>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Me()
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();

        var roles = await userManager.GetRolesAsync(user);
        return OkResponse(new
        {
            user.Id,
            user.Email,
            user.DisplayName,
            Roles = roles,
        });
    }
}
