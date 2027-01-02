using Finance.Domain.Budgets;
using Finance.Domain.Exceptions;

namespace Finance.Tests.Domain;

public class BudgetTests
{
    [Fact]
    public void BudgetIsCreatedWithCorrectValues()
    {
        Guid categoryId = Guid.NewGuid();

        var budget = new Budget(
            categoryId,
            new DateOnly(2027, 1, 15),
            60000);

        Assert.NotEqual(Guid.Empty, budget.Id);
        Assert.Equal(categoryId, budget.CategoryId);
        Assert.Equal(new DateOnly(2027, 1, 1), budget.PeriodStart);
        Assert.Equal(60000L, budget.LimitPlnGrosz);
    }

    [Theory]
    [InlineData(0L)]
    [InlineData(-100L)]
    public void BudgetRejectsInvalidLimit(long limit)
    {
        Assert.Throws<DomainValidationException>(() =>
            new Budget(
                Guid.NewGuid(),
                new DateOnly(2027, 1, 1),
                limit));
    }

    [Fact]
    public void BudgetRejectsEmptyCategoryId()
    {
        Assert.Throws<DomainValidationException>(() =>
            new Budget(
                Guid.Empty,
                new DateOnly(2027, 1, 1),
                60000));
    }

    [Fact]
    public void BudgetAllowsChangingLimit()
    {
        var budget = new Budget(
            Guid.NewGuid(),
            new DateOnly(2027, 1, 1),
            60000);

        budget.ChangeLimit(80000);

        Assert.Equal(80000L, budget.LimitPlnGrosz);
    }

    [Theory]
    [InlineData(0L)]
    [InlineData(-100L)]
    public void InvalidLimitChangePreservesPreviousLimit(long limit)
    {
        var budget = new Budget(
            Guid.NewGuid(),
            new DateOnly(2027, 1, 1),
            60000);

        Assert.Throws<DomainValidationException>(() =>
            budget.ChangeLimit(limit));

        Assert.Equal(60000L, budget.LimitPlnGrosz);
    }
    [Theory]
    [InlineData(0L, BudgetUsageStatus.WithinLimit)]
    [InlineData(50000L, BudgetUsageStatus.WithinLimit)]
    [InlineData(79999L, BudgetUsageStatus.WithinLimit)]
    [InlineData(80000L, BudgetUsageStatus.Warning)]
    [InlineData(99999L, BudgetUsageStatus.Warning)]
    [InlineData(100000L, BudgetUsageStatus.LimitReached)]
    [InlineData(100001L, BudgetUsageStatus.Exceeded)]
    [InlineData(120000L, BudgetUsageStatus.Exceeded)]
    public void CalculateUsageReturnsCorrectStatus(
    long spentPlnGrosz,
    BudgetUsageStatus expectedStatus)
    {
        var budget = new Budget(
            Guid.NewGuid(),
            new DateOnly(2027, 1, 1),
            100000L);

        var result = budget.CalculateUsage(spentPlnGrosz);

        Assert.Equal(expectedStatus, result.Status);
    }
    [Theory]
    [InlineData(0L, 100000L, 0L, 0)]
    [InlineData(85000L, 15000L, 0L, 85)]
    [InlineData(100000L, 0L, 0L, 100)]
    [InlineData(120000L, 0L, 20000L, 120)]
    public void CalculateUsageReturnsCorrectAmounts(
    long spentPlnGrosz,
    long expectedRemaining,
    long expectedExceeded,
    int expectedPercent)
    {
        var budget = new Budget(
            Guid.NewGuid(),
            new DateOnly(2027, 1, 1),
            100000L);

        var result = budget.CalculateUsage(spentPlnGrosz);

        Assert.Equal((decimal)spentPlnGrosz, result.SpentPlnGrosz);
        Assert.Equal((decimal)expectedRemaining, result.RemainingPlnGrosz);
        Assert.Equal((decimal)expectedExceeded, result.ExceededPlnGrosz);
        Assert.Equal((decimal)expectedPercent, result.UsagePercent);
    }
    [Fact]
    public void CalculateUsageRejectsNegativeSpending()
    {
        var budget = new Budget(
            Guid.NewGuid(),
            new DateOnly(2027, 1, 1),
            100000L);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => budget.CalculateUsage(-1m));
    }

    [Fact]
    public void CalculateUsageRejectsFractionalGrosz()
    {
        var budget = new Budget(
            Guid.NewGuid(),
            new DateOnly(2027, 1, 1),
            100000L);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => budget.CalculateUsage(100.5m));
    }
}