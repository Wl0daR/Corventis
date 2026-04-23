namespace NexusWMS.Domain.Exceptions;

/// <summary>Thrown when a SKU string does not meet the required format.</summary>
public sealed class InvalidSkuException(string value)
    : DomainException($"SKU value '{value}' is invalid. SKU must be 3–20 uppercase alphanumeric characters with optional hyphens.")
{
    /// <summary>Gets the invalid SKU value.</summary>
    public string Value { get; } = value;
}
