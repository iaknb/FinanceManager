using Finance.Domain.Exceptions;

namespace Finance.Domain.Budgets;

public sealed class Budget
{
    public Guid Id { get; private set; }
    public Guid CategoryId { get; private set; }
    public DateOnly PeriodStart { get; private set; }
    public long LimitPlnGrosz { get; private set; }

    private Budget()
    {

    }
    public Budget(
        Guid categoryId,
        DateOnly month,
        long limitPlnGrosz)
    {
        if (categoryId == Guid.Empty)
        {
            throw new DomainValidationException(
                "Identyfikator kategorii jest nieprawidłowy.");
        }

        Id = Guid.NewGuid();
        CategoryId = categoryId;
        PeriodStart = new MonthPeriod(month).Start;

        ChangeLimit(limitPlnGrosz);
    }

    public void ChangeLimit(long limitPlnGrosz)
    {
        if (limitPlnGrosz <= 0)
        {
            throw new DomainValidationException(
                "Limit budżetu musi być większy od zera.");
        }

        LimitPlnGrosz = limitPlnGrosz;
    }
    public BudgetUsage CalculateUsage(decimal spentPlnGrosz)
    {
        if (spentPlnGrosz < 0 || spentPlnGrosz != decimal.Truncate(spentPlnGrosz))
        {
            throw new ArgumentOutOfRangeException(nameof(spentPlnGrosz));
        }
        decimal usagePercent = spentPlnGrosz / LimitPlnGrosz * 100m;
        decimal remaining = Math.Max(0m, LimitPlnGrosz - spentPlnGrosz);
        decimal exceeded = Math.Max(0m, spentPlnGrosz - LimitPlnGrosz);

        BudgetUsageStatus status;

        if (spentPlnGrosz > LimitPlnGrosz)
        {
            status = BudgetUsageStatus.Exceeded;
        }
        else if (spentPlnGrosz == LimitPlnGrosz)
        {
            status = BudgetUsageStatus.LimitReached;
        }
        else if (spentPlnGrosz >= LimitPlnGrosz * 0.8m)
        {
            status = BudgetUsageStatus.Warning;
        }
        else
        {
            status = BudgetUsageStatus.WithinLimit;
        }

        return new BudgetUsage(
            spentPlnGrosz,
            remaining,
            exceeded,
            usagePercent,
            status);
    }
}