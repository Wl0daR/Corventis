namespace NexusWMS.Domain.ValueObjects;

/// <summary>
/// Immutable value object representing a physical address.
/// </summary>
/// <param name="Street">Street name and number.</param>
/// <param name="City">City name.</param>
/// <param name="PostalCode">Postal or ZIP code.</param>
/// <param name="Country">Country name or ISO code.</param>
public sealed record Address(string Street, string City, string PostalCode, string Country)
{
    /// <summary>Returns a human-readable single-line representation of the address.</summary>
    public override string ToString() => $"{Street}, {PostalCode} {City}, {Country}";
}
