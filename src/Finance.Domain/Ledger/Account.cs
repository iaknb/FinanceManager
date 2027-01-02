using Finance.Domain.Exceptions;

namespace Finance.Domain.Ledger;

public sealed class Account
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public Currency Currency { get; private set; }
    public long OpeningBalanceMinor { get; private set; }

    private Account() { }

    public Account(string name, Currency currency, long openingBalanceMinor)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainValidationException("Nazwa konta nie może być pusta.");

        if (openingBalanceMinor < 0)
            throw new DomainValidationException("Saldo otwarcia nie może być ujemne.");

        Id = Guid.NewGuid();
        Name = name.Trim();
        Currency = currency;
        OpeningBalanceMinor = openingBalanceMinor;
    }

    public void Rename(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new DomainValidationException("Nazwa konta nie może być pusta.");

        Name = newName.Trim();
    }
}