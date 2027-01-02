using Finance.Domain.Exceptions;

namespace Finance.Domain.Ledger;

public sealed class Transfer
{
    public Guid Id { get; private set; }
    public Guid FromAccountId { get; private set; }
    public Guid ToAccountId { get; private set; }
    public long FromAmountMinor { get; private set; }
    public long ToAmountMinor { get; private set; }
    public DateOnly Date { get; private set; }
    public string? Description { get; private set; }

    private Transfer() { }

    public Transfer(
        Guid fromAccountId,
        Guid toAccountId,
        long fromAmountMinor,
        long toAmountMinor,
        DateOnly date,
        string? description = null)
    {
        if (fromAccountId == Guid.Empty || toAccountId == Guid.Empty)
            throw new DomainValidationException("Oba konta przelewu są wymagane.");

        if (fromAccountId == toAccountId)
            throw new DomainValidationException("Konto źródłowe i docelowe muszą być różne.");

        if (fromAmountMinor <= 0 || toAmountMinor <= 0)
            throw new DomainValidationException("Kwoty przelewu muszą być większe od zera.");

        Id = Guid.NewGuid();
        FromAccountId = fromAccountId;
        ToAccountId = toAccountId;
        FromAmountMinor = fromAmountMinor;
        ToAmountMinor = toAmountMinor;
        Date = date;
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }
}