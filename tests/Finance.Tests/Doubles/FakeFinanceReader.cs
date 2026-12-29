using Finance.Application.Contracts;

namespace Finance.Tests.Doubles;

internal sealed class FakeFinanceReader : IFinanceReader
{
    public List<EntryRow> Entries { get; } = [];
    public Dictionary<Guid, CategoryInfo> Categories { get; } = [];
    public Dictionary<Guid, string> AccountCurrencies { get; } = [];
    public HashSet<PaymentKey> PaidPeriods { get; } = [];

    public Task<IReadOnlyList<EntryRow>> ReadAsync(
        DateOnly from, DateOnly toExclusive, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        var rows = Entries.Where(row => row.Date >= from && row.Date < toExclusive);
        return Task.FromResult<IReadOnlyList<EntryRow>>(rows.ToList());
    }

    public Task<CategoryInfo?> FindCategoryAsync(Guid id, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        return Task.FromResult(Categories.GetValueOrDefault(id));
    }

    public Task<string?> AccountCurrencyAsync(Guid accountId, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        return Task.FromResult(AccountCurrencies.GetValueOrDefault(accountId));
    }

    public Task<IReadOnlyList<PaymentKey>> PaidInPeriodAsync(
        DateOnly fromMonth, DateOnly toMonthExclusive, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        var keys = PaidPeriods.Where(key =>
            key.PeriodStart >= fromMonth && key.PeriodStart < toMonthExclusive);
        return Task.FromResult<IReadOnlyList<PaymentKey>>(keys.ToList());
    }
}
