using Finance.Domain.Budgets;

namespace Finance.Application.Budgets;

public sealed record CreateBudgetRequest(
    Guid CategoryId,
    DateOnly Month,
    decimal LimitPln);

public sealed record UpdateBudgetRequest(
    decimal LimitPln);

public sealed record BudgetResponse(
    Guid Id,
    Guid CategoryId,
    DateOnly PeriodStart,
    decimal LimitPln);

public sealed record BudgetUsageResponse(
    Guid Id,
    Guid CategoryId,
    DateOnly PeriodStart,
    decimal LimitPln,
    decimal SpentPln,
    decimal RemainingPln,
    decimal ExceededPln,
    decimal UsagePercent,
    BudgetUsageStatus Status);