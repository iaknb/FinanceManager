namespace Finance.Domain.Ledger;

public enum Currency
{
    PLN,
    EUR,
    USD
}

public enum LedgerEntryKind
{
    Income,
    Expense
}

public enum ExchangeRateSource
{
    PlnFixed,
    NbpTableA,
    Manual
}