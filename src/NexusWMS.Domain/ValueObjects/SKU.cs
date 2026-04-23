using System.Text.RegularExpressions;
using NexusWMS.Domain.Exceptions;

namespace NexusWMS.Domain.ValueObjects;

/// <summary>
/// Immutable value object representing a Stock Keeping Unit identifier.
/// Format: 3–20 uppercase alphanumeric characters, optionally separated by hyphens.
/// </summary>
public sealed record SKU
{
    private static readonly Regex _pattern = new(@"^[A-Z0-9]{3,20}(-[A-Z0-9]{1,10})*$", RegexOptions.Compiled);

    /// <summary>Gets the raw SKU string value.</summary>
    public string Value { get; }

    /// <summary>
    /// Initialises a new <see cref="SKU"/> instance, validating the format.
    /// </summary>
    /// <param name="value">The raw SKU string.</param>
    /// <exception cref="InvalidSkuException">Thrown when <paramref name="value"/> does not match the required pattern.</exception>
    public SKU(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || !_pattern.IsMatch(value))
            throw new InvalidSkuException(value);

        Value = value;
    }

    /// <summary>Returns the raw SKU string.</summary>
    public override string ToString() => Value;

    /// <summary>Implicitly converts a <see cref="SKU"/> to its string value.</summary>
    public static implicit operator string(SKU sku) => sku.Value;

    /// <summary>Explicitly converts a string to a <see cref="SKU"/>.</summary>
    public static explicit operator SKU(string value) => new(value);
}
