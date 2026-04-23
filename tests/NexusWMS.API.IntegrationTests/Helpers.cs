using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace NexusWMS.API.IntegrationTests;

public sealed record ApiResponseDto<T>(bool Success, T? Data, string[] Errors);
public sealed record TokenResponseDto(string AccessToken, DateTime ExpiresAt);
public sealed record WarehouseDto(Guid Id, string Name, string Street, string City, string PostalCode, string Country, decimal Capacity, DateTime CreatedAt);
public sealed record PagedResultDto<T>(IList<T> Items, int TotalCount, int PageNumber, int PageSize);

public static class HttpClientExtensions
{
    public static async Task AuthenticateAsync(this HttpClient client, string email = "admin@nexuswms.local", string password = "Admin123!")
    {
        var response = await client.PostAsJsonAsync("/api/v1/auth/login", new { Email = email, Password = password });
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<ApiResponseDto<TokenResponseDto>>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", body!.Data!.AccessToken);
    }
}
