using Finance.Domain.Exceptions;

namespace Finance.Domain.Ledger;

public sealed class Transaction
{
    public Guid Id { get; private set; }
    public Guid AccountId { get; private set; }
    public Guid CategoryId { get; private set; }
    public LedgerEntryKind Kind { get; private set; }
    public long AmountMinor { get; private set; }
    public DateOnly Date { get; private set; }
    public string? Description { get; private set; }

    public decimal ExchangeRate { get; private set; }
    public DateOnly ExchangeRateDate { get; private set; }
    public ExchangeRateSource ExchangeRateSource { get; private set; }
    public long AmountPlnGrosz { get; private set; }

    public Guid? BillId { get; private set; }
    public DateOnly? BillPeriodStart { get; private set; }

    private Transaction() { }

    public Transaction(
        Guid accountId,
        Guid categoryId,
        LedgerEntryKind kind,
        long amountMinor,
        DateOnly date,
        string? description,
        decimal exchangeRate,
        DateOnly exchangeRateDate,
        ExchangeRateSource exchangeRateSource,
        Guid? billId = null,
        DateOnly? billPeriodStart = null)
    {
        ValidateIds(accountId, categoryId);
        ValidateBillLink(billId, billPeriodStart, kind);

        Id = Guid.NewGuid();
        AccountId = accountId;
        CategoryId = categoryId;
        Kind = kind;
        AmountMinor = ValidatePositiveAmount(amountMinor);
        Date = date;
        Description = NormalizeDescription(description);
        ApplyValuation(exchangeRate, exchangeRateDate, exchangeRateSource);
        BillId = billId;
        BillPeriodStart = billPeriodStart;
    }

    public void Update(
        Guid accountId,
        Guid categoryId,
        LedgerEntryKind kind,
        long amountMinor,
        DateOnly date,
        string? description,
        decimal exchangeRate,
        DateOnly exchangeRateDate,
        ExchangeRateSource exchangeRateSource)
    {
        ValidateIds(accountId, categoryId);
        ValidateBillLink(BillId, BillPeriodStart, kind);

        AccountId = accountId;
        CategoryId = categoryId;
        Kind = kind;
        AmountMinor = ValidatePositiveAmount(amountMinor);
        Date = date;
        Description = NormalizeDescription(description);
        ApplyValuation(exchangeRate, exchangeRateDate, exchangeRateSource);
    }

    private void ApplyValuation(decimal exchangeRate, DateOnly exchangeRateDate, ExchangeRateSource source)
    {
        AmountPlnGrosz = MoneyMath.ConvertToPlnGrosz(AmountMinor, exchangeRate);
        ExchangeRate = exchangeRate;
        ExchangeRateDate = exchangeRateDate;
        ExchangeRateSource = source;
    }

    private static void ValidateIds(Guid accountId, Guid categoryId)
    {
        if (accountId == Guid.Empty)
            throw new DomainValidationException("Konto jest wymagane.");
        if (categoryId == Guid.Empty)
            throw new DomainValidationException("Kategoria jest wymagana.");
    }

    private static long ValidatePositiveAmount(long amountMinor)
    {
        if (amountMinor <= 0)
            throw new DomainValidationException("Kwota operacji musi być większa od zera.");
        return amountMinor;
    }

    private static void ValidateBillLink(Guid? billId, DateOnly? billPeriodStart, LedgerEntryKind kind)
    {
        if (billId.HasValue != billPeriodStart.HasValue)
            throw new DomainValidationException("Powiązanie z rachunkiem wymaga jednocześnie BillId i PeriodStart.");

        if (billId.HasValue && kind != LedgerEntryKind.Expense)
            throw new DomainValidationException("Płatność rachunku może być wyłącznie wydatkiem.");
    }

    private static string? NormalizeDescription(string? description)
        => string.IsNullOrWhiteSpace(description) ? null : description.Trim();
}