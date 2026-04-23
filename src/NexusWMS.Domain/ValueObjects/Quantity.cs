using NexusWMS.Domain.Exceptions;

namespace NexusWMS.Domain.ValueObjects;

/// <summary>
/// Immutable value object representing a non-negative integer quantity.
/// </summary>
public sealed record Quantity
{
    /// <summary>Gets the zero quantity singleton.</summary>
    public static readonly Quantity Zero = new(0);

    /// <summary>Gets the underlying integer value.</summary>
    public int Value { get; }

    /// <summary>
    /// Initialises a new <see cref="Quantity"/> instance.
    /// </summary>
    /// <param name="value">The integer quantity value; must be &gt;= 0.</param>
    /// <exception cref="InvalidQuantityException">Thrown when <paramref name="value"/> is negative.</exception>
    public Quantity(int value)
    {
        if (value < 0)
            throw new InvalidQuantityException(value);

        Value = value;
    }

    /// <summary>Adds two quantities together.</summary>
    public static Quantity operator +(Quantity a, Quantity b) => new(a.Value + b.Value);

    /// <summary>Subtracts one quantity from another.</summary>
    /// <exception cref="InvalidQuantityException">Thrown when the result would be negative.</exception>
    public static Quantity operator -(Quantity a, Quantity b) => new(a.Value - b.Value);

    /// <summary>Compares whether one quantity is greater than another.</summary>
    public static bool operator >(Quantity a, Quantity b) => a.Value > b.Value;

    /// <summary>Compares whether one quantity is less than another.</summary>
    public static bool operator <(Quantity a, Quantity b) => a.Value < b.Value;

    /// <summary>Compares whether one quantity is greater than or equal to another.</summary>
    public static bool operator >=(Quantity a, Quantity b) => a.Value >= b.Value;

    /// <summary>Compares whether one quantity is less than or equal to another.</summary>
    public static bool operator <=(Quantity a, Quantity b) => a.Value <= b.Value;

    /// <summary>Implicitly converts a <see cref="Quantity"/> to its integer value.</summary>
    public static implicit operator int(Quantity q) => q.Value;

    /// <summary>Explicitly converts an integer to a <see cref="Quantity"/>.</summary>
    public static explicit operator Quantity(int value) => new(value);

    /// <summary>Returns the string representation of the value.</summary>
    public override string ToString() => Value.ToString();
}
