namespace NexusWMS.ApiClient.Services;

public interface ITokenStore
{
    Task<string?> GetTokenAsync();
    Task SetTokenAsync(string token);
    Task ClearAsync();
    Task<bool> IsAuthenticatedAsync();
    Task<string?> GetEmailAsync();
    Task SetEmailAsync(string email);
}
