namespace Corventis.SharedKernel.ValueObjects;

public sealed record Address(string Street, string City, string PostalCode, string Country)
{
    public static Address Empty => new(string.Empty, string.Empty, string.Empty, string.Empty);
}
