namespace Finance.Domain.Budgets;

public sealed record BudgetUsage(
    decimal SpentPlnGrosz,
    decimal RemainingPlnGrosz,
    decimal ExceededPlnGrosz,
    decimal UsagePercent,
    BudgetUsageStatus Status);
