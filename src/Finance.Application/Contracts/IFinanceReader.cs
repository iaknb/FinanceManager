namespace Finance.Application.Contracts;

public interface IFinanceReader
{
    Task<IReadOnlyList<EntryRow>> ReadAsync(
        DateOnly from, DateOnly toExclusive, CancellationToken ct);

    Task<CategoryInfo?> FindCategoryAsync(Guid id, CancellationToken ct);

    Task<string?> AccountCurrencyAsync(Guid accountId, CancellationToken ct);

    Task<IReadOnlyList<PaymentKey>> PaidInPeriodAsync(
        DateOnly fromMonth, DateOnly toMonthExclusive, CancellationToken ct);
}
