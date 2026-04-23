namespace NexusWMS.API.Common.Responses;

/// <summary>
/// Uniform envelope for all API responses.
/// Successful responses carry <see cref="Data"/>; error responses carry <see cref="Errors"/>.
/// </summary>
/// <typeparam name="T">The payload type.</typeparam>
public sealed class ApiResponse<T>
{
    /// <summary>Gets whether the request succeeded.</summary>
    public bool Success { get; init; }

    /// <summary>Gets the response payload (non-null on success).</summary>
    public T? Data { get; init; }

    /// <summary>Gets the list of error messages (non-empty on failure).</summary>
    public string[] Errors { get; init; } = [];

    /// <summary>Creates a successful response wrapping <paramref name="data"/>.</summary>
    public static ApiResponse<T> Ok(T data) => new() { Success = true, Data = data };

    /// <summary>Creates a failed response with the given <paramref name="errors"/>.</summary>
    public static ApiResponse<T> Fail(params IEnumerable<string> errors) =>
        new() { Success = false, Errors = [.. errors] };
}

/// <summary>Non-generic convenience wrapper for commands that return no payload.</summary>
public static class ApiResponse
{
    /// <summary>Creates a successful empty response.</summary>
    public static ApiResponse<object?> Ok() => ApiResponse<object?>.Ok(null);

    /// <summary>Creates a failed response with the given <paramref name="errors"/>.</summary>
    public static ApiResponse<object?> Fail(params IEnumerable<string> errors) =>
        ApiResponse<object?>.Fail(errors);
}
