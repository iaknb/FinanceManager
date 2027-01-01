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
}