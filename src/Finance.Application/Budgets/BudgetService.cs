using Finance.Application.Contracts;
using Finance.Application.Exceptions;
using Finance.Domain;
using Finance.Domain.Budgets;
using Finance.Domain.Exceptions;

namespace Finance.Application.Budgets;

public sealed class BudgetService
{
    private readonly IBudgetRepository _budgetRepository;
    private readonly IFinanceReader _financeReader;
    public BudgetService(
        IBudgetRepository budgetRepository,
        IFinanceReader financeReader)
    {
        _budgetRepository = budgetRepository;
        _financeReader = financeReader;
    }
    public async Task<BudgetResponse> CreateAsync(
        CreateBudgetRequest request,
        CancellationToken ct)
    {
        ValidateMonth(request.Month);

        var budget = new Budget(
            request.CategoryId,
            request.Month,
            ConvertLimitToGrosz(request.LimitPln));

        var Category = await _financeReader.FindCategoryAsync(
            request.CategoryId,
            ct);

        if (Category is null)
        {
            throw new NotFoundException("Nie znaleziono kategorii o podanym identyfikatorze.");
        }
        if (Category.Kind != EntryKind.Expense)
        {
            throw new DomainValidationException("Budżet można utworzyć tylko dla kategorii wydatków.");
        }
        if (Category.IsArchived)
        {
            throw new DomainValidationException("Budżet nie może być utworzony dla zarchiwizowanej kategorii.");
        }
        var existingBudget = await _budgetRepository.FindByCategoryAndPeriodAsync(
            budget.CategoryId,
            budget.PeriodStart,
            ct);
        if(existingBudget is not null)
        {
            throw new ConflictException("Budżet dla tej kategorii i miesiąca już istnieje.");
        }
        await _budgetRepository.AddAsync(budget, ct);
        return ToResponse(budget);
    }
    private static long ConvertLimitToGrosz(decimal limitPln)
    {
        if(limitPln <= 0|| limitPln > long.MaxValue / 100m)
        {
            throw new DomainValidationException("Limit budżetu musi być większy od zera i nie może przekraczać maksymalnej wartości.");
        }
        decimal grosz = limitPln * 100m;
        if(grosz != decimal.Truncate(grosz))
        {
            throw new DomainValidationException("Limit budżetu moze miec maksymalnie dwa miejsca po przecinku");
        }
        return (long)grosz;
    }
    private static void ValidateMonth(DateOnly month)
    {
        if ((month.Year == 1 && month.Month == 1) || (month.Year == 9999 && month.Month == 12))
        {
            throw new DomainValidationException("Nieprawidłowy miesiąc budżetu.");
        }
    }
    private static BudgetResponse ToResponse(Budget budget)
    {
        return new BudgetResponse(
            budget.Id,
            budget.CategoryId,
            budget.PeriodStart,
            budget.LimitPlnGrosz / 100m);
    }
    private async Task<Budget> FindRequiredBudgetAsync(
        Guid id,
        CancellationToken ct)
    {
        var budget = await _budgetRepository.FindByIdAsync(id, ct);
        if (budget is null)
        {
            throw new NotFoundException("Nie znaleziono budżetu o podanym identyfikatorze.");
        }
        return budget;
    }
    public async Task<BudgetResponse> GetAsync(
        Guid id,
        CancellationToken ct)
    {
        var budget = await FindRequiredBudgetAsync(id, ct);
        return ToResponse(budget);
    }
    public async Task<BudgetResponse> UpdateAsync(
        Guid id,
        UpdateBudgetRequest request,
        CancellationToken ct)
    {
        var budget = await FindRequiredBudgetAsync(id, ct);
        budget.ChangeLimit(ConvertLimitToGrosz(request.LimitPln));
        await _budgetRepository.UpdateAsync(budget, ct);
        return ToResponse(budget);
    }
    public async Task DeleteAsync(
        Guid id,
        CancellationToken ct)
    {
        var budget = await FindRequiredBudgetAsync(id, ct);

        await _budgetRepository.DeleteAsync(budget, ct);
    }
    public async Task<IReadOnlyList<BudgetUsageResponse>> ReadMonthlyAsync(
    DateOnly month,
    CancellationToken ct)
    {
        ValidateMonth(month);
        var period = new MonthPeriod(month);
        var budgets = await _budgetRepository.ReadByPeriodAsync(period.Start, ct);

        if (budgets.Count == 0)
        {
            return Array.Empty<BudgetUsageResponse>();
        }

        var entries = await _financeReader.ReadAsync(
            period.Start,
            period.EndExclusive,
            ct);

        var spentByCategory = entries
            .Where(entry => entry.Kind == EntryKind.Expense)
            .GroupBy(entry => entry.CategoryId)
            .ToDictionary(
                group => group.Key,
                group => group.Sum(entry => (decimal)entry.AmountPlnGrosz));

        return budgets.Select(budget =>
        {
            var spent = spentByCategory.GetValueOrDefault(budget.CategoryId);
            var usage = budget.CalculateUsage(spent);
            return new BudgetUsageResponse(
                budget.Id,
                budget.CategoryId,
                budget.PeriodStart,
                budget.LimitPlnGrosz / 100m,
                usage.SpentPlnGrosz / 100m,
                usage.RemainingPlnGrosz / 100m,
                usage.ExceededPlnGrosz / 100m,
                usage.UsagePercent,
                usage.Status);
        }).ToList();
    }
}