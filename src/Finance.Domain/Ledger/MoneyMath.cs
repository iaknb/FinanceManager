using Finance.Domain.Exceptions;

namespace Finance.Domain.Ledger;

public static class MoneyMath
{
    public static long ToMinorUnits(decimal amount)
    {
        if (amount < 0)
            throw new DomainValidationException("Kwota nie może być ujemna.");

        return (long)decimal.Round(amount * 100m, 0, MidpointRounding.AwayFromZero);
    }

    public static long ToPositiveMinorUnits(decimal amount)
    {
        if (amount <= 0)
            throw new DomainValidationException("Kwota musi być większa od zera.");

        return ToMinorUnits(amount);
    }

    public static decimal FromMinorUnits(long amountMinor) => amountMinor / 100m;

    public static long ConvertToPlnGrosz(long amountMinor, decimal exchangeRate)
    {
        if (amountMinor <= 0)
            throw new DomainValidationException("Kwota operacji musi być większa od zera.");

        if (exchangeRate <= 0)
            throw new DomainValidationException("Kurs wymiany musi być większy od zera.");

        return (long)decimal.Round(amountMinor * exchangeRate, 0, MidpointRounding.AwayFromZero);
    }
}