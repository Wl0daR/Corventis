namespace Corventis.SharedKernel.ValueObjects;

/// <summary>Value object reprezentujący kwotę pieniężną z walutą.</summary>
public sealed record Money(decimal Amount, string Currency)
{
    public static Money Zero(string currency = "PLN") => new(0, currency);

    public static Money operator +(Money a, Money b)
    {
        if (a.Currency != b.Currency)
            throw new InvalidOperationException($"Cannot add {a.Currency} and {b.Currency}");
        return new Money(a.Amount + b.Amount, a.Currency);
    }

    public static Money operator *(Money money, decimal multiplier) =>
        new(money.Amount * multiplier, money.Currency);

    public Money WithVat(decimal vatRate) =>
        new(Math.Round(Amount * (1 + vatRate), 2), Currency);

    public override string ToString() => $"{Amount:F2} {Currency}";
}
