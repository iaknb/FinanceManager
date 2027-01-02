using Finance.Domain.Budgets;

namespace Finance.Application.Budgets;

public interface IBudgetRepository
{
    Task<Budget?> FindByIdAsync(
        Guid id,
        CancellationToken ct);
    Task<Budget?> FindByCategoryAndPeriodAsync(
        Guid categoryId,
        DateOnly periodStart,
        CancellationToken ct);
    Task<IReadOnlyList<Budget>> ReadByPeriodAsync(
        DateOnly periodStart,
        CancellationToken ct);
    Task AddAsync(
        Budget budget,
        CancellationToken ct);
    Task UpdateAsync(
        Budget budget,
        CancellationToken ct);
    Task DeleteAsync(
        Budget budget,
        CancellationToken ct);
}