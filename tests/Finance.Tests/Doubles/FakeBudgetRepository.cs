using Finance.Application.Budgets;
using Finance.Domain.Budgets;

namespace Finance.Tests.Doubles;

internal sealed class FakeBudgetRepository : IBudgetRepository
{
    public Dictionary<Guid, Budget> Budgets { get; } = [];

    public int UpdateCallCount { get; private set; }

    public Task<Budget?> FindByIdAsync(
        Guid id,
        CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        return Task.FromResult(Budgets.GetValueOrDefault(id));
    }

    public Task<Budget?> FindByCategoryAndPeriodAsync(
        Guid categoryId,
        DateOnly periodStart,
        CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        var budget = Budgets.Values.SingleOrDefault(b =>
            b.CategoryId == categoryId &&
            b.PeriodStart == periodStart);
        return Task.FromResult(budget);
    }

    public Task<IReadOnlyList<Budget>> ReadByPeriodAsync(
        DateOnly periodStart,
        CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        var budgets = Budgets.Values
            .Where(b => b.PeriodStart == periodStart)
            .ToList();
        return Task.FromResult<IReadOnlyList<Budget>>(budgets);
    }

    public Task AddAsync(Budget budget, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        Budgets.Add(budget.Id, budget);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Budget budget, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        if (!Budgets.ContainsKey(budget.Id))
        {
            throw new InvalidOperationException(
                "Budget does not exist in test repository.");
        }
        Budgets[budget.Id] = budget;
        UpdateCallCount++;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Budget budget, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        if (!Budgets.Remove(budget.Id))
        {
            throw new InvalidOperationException(
                "Budget does not exist in test repository.");
        }
        return Task.CompletedTask;
    }
}