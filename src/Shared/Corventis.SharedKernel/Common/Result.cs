namespace Corventis.SharedKernel.Common;

/// <summary>Typ wynikowy eliminujący wyjątki w warstwie Application.</summary>
public sealed class Result<T>
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public T? Value { get; }
    public string Error { get; }

    private Result(T value) { IsSuccess = true; Value = value; Error = string.Empty; }
    private Result(string error) { IsSuccess = false; Error = error; Value = default; }

    public static Result<T> Success(T value) => new(value);
    public static Result<T> Failure(string error) => new(error);
}
