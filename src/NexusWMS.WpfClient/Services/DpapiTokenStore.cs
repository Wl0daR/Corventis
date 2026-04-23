using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using NexusWMS.ApiClient.Services;

namespace NexusWMS.WpfClient.Services;

/// <summary>
/// Stores JWT token encrypted with DPAPI (Windows Data Protection API).
/// Token is scoped to the current Windows user account.
/// </summary>
public sealed class DpapiTokenStore : ITokenStore
{
    private const string TokenFile = "nexuswms_token.dat";
    private const string EmailFile = "nexuswms_email.dat";

    private static string DataPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "NexusWMS");

    private static string TokenPath => Path.Combine(DataPath, TokenFile);
    private static string EmailPath => Path.Combine(DataPath, EmailFile);

    public Task<string?> GetTokenAsync()
    {
        var value = ReadProtected(TokenPath);
        return Task.FromResult(value);
    }

    public Task SetTokenAsync(string token)
    {
        WriteProtected(TokenPath, token);
        return Task.CompletedTask;
    }

    public Task<string?> GetEmailAsync()
        => Task.FromResult(ReadProtected(EmailPath));

    public Task SetEmailAsync(string email)
    {
        WriteProtected(EmailPath, email);
        return Task.CompletedTask;
    }

    public Task ClearAsync()
    {
        DeleteSafe(TokenPath);
        DeleteSafe(EmailPath);
        return Task.CompletedTask;
    }

    public async Task<bool> IsAuthenticatedAsync()
    {
        var token = await GetTokenAsync();
        if (string.IsNullOrEmpty(token)) return false;
        try
        {
            var parts = token.Split('.');
            if (parts.Length != 3) return false;
            var payload = parts[1];
            payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');
            var json = Encoding.UTF8.GetString(Convert.FromBase64String(payload));
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.TryGetProperty("exp", out var expEl))
                return DateTimeOffset.FromUnixTimeSeconds(expEl.GetInt64()) > DateTimeOffset.UtcNow;
            return true;
        }
        catch { return false; }
    }

    private static void WriteProtected(string path, string value)
    {
        Directory.CreateDirectory(DataPath);
        var plainBytes = Encoding.UTF8.GetBytes(value);
        var encrypted = ProtectedData.Protect(plainBytes, null, DataProtectionScope.CurrentUser);
        File.WriteAllBytes(path, encrypted);
    }

    private static string? ReadProtected(string path)
    {
        if (!File.Exists(path)) return null;
        try
        {
            var encrypted = File.ReadAllBytes(path);
            var plain = ProtectedData.Unprotect(encrypted, null, DataProtectionScope.CurrentUser);
            return Encoding.UTF8.GetString(plain);
        }
        catch { return null; }
    }

    private static void DeleteSafe(string path)
    {
        try { if (File.Exists(path)) File.Delete(path); } catch { }
    }
}
