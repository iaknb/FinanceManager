using Finance.Application.Budgets;
using Finance.Application.Contracts;
using Finance.Application.Exceptions;
using Finance.Domain.Budgets;
using Finance.Domain.Exceptions;
using Finance.Tests.Doubles;

namespace Finance.Tests.Application;

public class BudgetServiceTests
{
    private readonly FakeBudgetRepository _repository = new();
    private readonly FakeFinanceReader _financeReader = new();
    private readonly BudgetService _service;

    public BudgetServiceTests()
    {
        _service = new BudgetService(
            _repository, _financeReader);
    }

    private Guid CreateCategory(
        EntryKind kind = EntryKind.Expense,
        bool isArchived = false)
    {
        Guid id = Guid.NewGuid();

        _financeReader.Categories.Add(
            id, new CategoryInfo(id, kind, isArchived));

        return id;
    }

    [Fact]
    public async Task CreateAsyncCreatesValidBudget()
    {
        Guid categoryId = CreateCategory();

        var request = new CreateBudgetRequest(
            categoryId,
            new DateOnly(2027, 1, 15),
            600.25m);

        var response = await _service.CreateAsync(
            request, CancellationToken.None);

        var budget = Assert.Single(_repository.Budgets.Values);

        Assert.Equal(budget.Id, response.Id);
        Assert.Equal(categoryId, budget.CategoryId);
        Assert.Equal(new DateOnly(2027, 1, 1), budget.PeriodStart);
        Assert.Equal(60025L, budget.LimitPlnGrosz);
        Assert.Equal(600.25m, response.LimitPln);
    }

    public static TheoryData<decimal> InvalidLimits => new()
    {
        0m,
        -100m,
        0.001m,
        long.MaxValue / 100m + 0.01m,
        decimal.MaxValue
    };

    [Theory]
    [MemberData(nameof(InvalidLimits))]
    public async Task CreateAsyncRejectsInvalidLimit(decimal limit)
    {
        Guid categoryId = CreateCategory();

        var request = new CreateBudgetRequest(
            categoryId,
            new DateOnly(2027, 1, 1),
            limit);

        await Assert.ThrowsAsync<DomainValidationException>(
            () => _service.CreateAsync(
                request, CancellationToken.None));

        Assert.Empty(_repository.Budgets);
    }
    [Fact]
    public async Task CreateAsyncRejectsMissingCategory()
    {
        var request = new CreateBudgetRequest(
            Guid.NewGuid(),
            new DateOnly(2027, 1, 1),
            600m);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.CreateAsync(
                request, CancellationToken.None));

        Assert.Empty(_repository.Budgets);
    }

    [Theory]
    [InlineData(EntryKind.Income, false)]
    [InlineData(EntryKind.Expense, true)]
    public async Task CreateAsyncRejectsInvalidCategory(
        EntryKind kind,
        bool isArchived)
    {
        Guid categoryId = CreateCategory(kind, isArchived);

        var request = new CreateBudgetRequest(
            categoryId,
            new DateOnly(2027, 1, 1),
            600m);

        await Assert.ThrowsAsync<DomainValidationException>(
            () => _service.CreateAsync(
                request, CancellationToken.None));

        Assert.Empty(_repository.Budgets);
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(9999, 12)]
    public async Task CreateAsyncRejectsInvalidMonth(
        int year,
        int month)
    {
        Guid categoryId = CreateCategory();

        var request = new CreateBudgetRequest(
            categoryId,
            new DateOnly(year, month, 1),
            600m);

        await Assert.ThrowsAsync<DomainValidationException>(
            () => _service.CreateAsync(
                request, CancellationToken.None));

        Assert.Empty(_repository.Budgets);
    }

    [Fact]
    public async Task CreateAsyncRejectsDuplicateBudget()
    {
        Guid categoryId = CreateCategory();

        var firstRequest = new CreateBudgetRequest(
            categoryId,
            new DateOnly(2027, 1, 1),
            600m);

        await _service.CreateAsync(
            firstRequest, CancellationToken.None);

        var duplicateRequest = new CreateBudgetRequest(
            categoryId,
            new DateOnly(2027, 1, 15),
            800m);

        await Assert.ThrowsAsync<ConflictException>(
            () => _service.CreateAsync(
                duplicateRequest, CancellationToken.None));

        var budget = Assert.Single(_repository.Budgets.Values);

        Assert.Equal(60000L, budget.LimitPlnGrosz);
    }

    [Fact]
    public async Task CreateAsyncAllowsDifferentCategoriesAndMonths()
    {
        Guid firstCategory = CreateCategory();
        Guid secondCategory = CreateCategory();

        await _service.CreateAsync(
            new CreateBudgetRequest(
                firstCategory, new DateOnly(2027, 1, 1), 600m),
            CancellationToken.None);

        await _service.CreateAsync(
            new CreateBudgetRequest(
                firstCategory, new DateOnly(2027, 2, 1), 800m),
            CancellationToken.None);

        await _service.CreateAsync(
            new CreateBudgetRequest(
                secondCategory, new DateOnly(2027, 1, 1), 300m),
            CancellationToken.None);

        Assert.Equal(3, _repository.Budgets.Count);
    }
    private Budget SeedBudget(long limitPlnGrosz = 60000)
    {
        var budget = new Budget(
            CreateCategory(),
            new DateOnly(2027, 1, 1),
            limitPlnGrosz);

        _repository.Budgets.Add(budget.Id, budget);

        return budget;
    }
    [Fact]
    public async Task GetAsyncReturnsExistingBudget()
    {
        var budget = SeedBudget();

        var response = await _service.GetAsync(
            budget.Id, CancellationToken.None);

        Assert.Equal(budget.Id, response.Id);
        Assert.Equal(budget.CategoryId, response.CategoryId);
        Assert.Equal(budget.PeriodStart, response.PeriodStart);
        Assert.Equal(600m, response.LimitPln);
    }

    [Fact]
    public async Task GetAsyncRejectsMissingBudget()
    {
        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.GetAsync(
                Guid.NewGuid(), CancellationToken.None));
    }
    [Fact]
    public async Task UpdateAsyncChangesBudgetLimit()
    {
        var budget = SeedBudget();

        var request = new UpdateBudgetRequest(800.50m);

        var response = await _service.UpdateAsync(
            budget.Id, request, CancellationToken.None);

        Assert.Equal(budget.Id, response.Id);
        Assert.Equal(800.50m, response.LimitPln);
        Assert.Equal(80050L, budget.LimitPlnGrosz);
        Assert.Equal(1, _repository.UpdateCallCount);
    }

    [Theory]
    [MemberData(nameof(InvalidLimits))]
    public async Task UpdateAsyncRejectsInvalidLimit(decimal limit)
    {
        var budget = SeedBudget();

        var request = new UpdateBudgetRequest(limit);

        await Assert.ThrowsAsync<DomainValidationException>(
            () => _service.UpdateAsync(
                budget.Id, request, CancellationToken.None));

        Assert.Equal(60000L, budget.LimitPlnGrosz);
        Assert.Equal(0, _repository.UpdateCallCount);
    }

    [Fact]
    public async Task UpdateAsyncRejectsMissingBudget()
    {
        var request = new UpdateBudgetRequest(800m);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.UpdateAsync(
                Guid.NewGuid(), request, CancellationToken.None));

        Assert.Equal(0, _repository.UpdateCallCount);
    }
    [Fact]
    public async Task DeleteAsyncRemovesOnlySelectedBudget()
    {
        var firstBudget = SeedBudget();
        var secondBudget = SeedBudget(30000);

        await _service.DeleteAsync(
            firstBudget.Id, CancellationToken.None);

        var remainingBudget = Assert.Single(
            _repository.Budgets.Values);

        Assert.Equal(secondBudget.Id, remainingBudget.Id);
    }

    [Fact]
    public async Task DeleteAsyncRejectsMissingBudget()
    {
        var budget = SeedBudget();

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.DeleteAsync(
                Guid.NewGuid(), CancellationToken.None));

        Assert.Single(_repository.Budgets);
        Assert.True(_repository.Budgets.ContainsKey(budget.Id));
    }
    [Fact]
    public async Task ReadMonthlyAsyncGroupsExpensesByCategory()
    {
        var foodBudget = SeedBudget(100000L);
        var transportBudget = SeedBudget(60000L);

        _financeReader.Entries.AddRange(
        [
            new EntryRow(new DateOnly(2027, 1, 5),
            foodBudget.CategoryId, "Food", EntryKind.Expense, 50000L),

        new EntryRow(new DateOnly(2027, 1, 10),
            foodBudget.CategoryId, "Food", EntryKind.Expense, 35000L),

        new EntryRow(new DateOnly(2027, 1, 15),
            transportBudget.CategoryId, "Transport", EntryKind.Expense, 15000L)
        ]);

        var result = await _service.ReadMonthlyAsync(
            new DateOnly(2027, 1, 1),
            CancellationToken.None);

        Assert.Equal(2, result.Count);

        var food = Assert.Single(
            result, item => item.Id == foodBudget.Id);

        var transport = Assert.Single(
            result, item => item.Id == transportBudget.Id);

        Assert.Equal(850m, food.SpentPln);
        Assert.Equal(150m, food.RemainingPln);
        Assert.Equal(85m, food.UsagePercent);
        Assert.Equal(BudgetUsageStatus.Warning, food.Status);

        Assert.Equal(150m, transport.SpentPln);
        Assert.Equal(450m, transport.RemainingPln);
        Assert.Equal(25m, transport.UsagePercent);
        Assert.Equal(BudgetUsageStatus.WithinLimit, transport.Status);
    }

    [Fact]
    public async Task ReadMonthlyAsyncIncludesOnlySelectedMonth()
    {
        var budget = SeedBudget(100000L);

        _financeReader.Entries.AddRange(
        [
            new EntryRow(new DateOnly(2026, 12, 31),
            budget.CategoryId, "Food", EntryKind.Expense, 10000L),

        new EntryRow(new DateOnly(2027, 1, 1),
            budget.CategoryId, "Food", EntryKind.Expense, 20000L),

        new EntryRow(new DateOnly(2027, 1, 31),
            budget.CategoryId, "Food", EntryKind.Expense, 30000L),

        new EntryRow(new DateOnly(2027, 2, 1),
            budget.CategoryId, "Food", EntryKind.Expense, 40000L)
        ]);

        var result = await _service.ReadMonthlyAsync(
            new DateOnly(2027, 1, 15),
            CancellationToken.None);

        var usage = Assert.Single(result);

        Assert.Equal(new DateOnly(2027, 1, 1), usage.PeriodStart);
        Assert.Equal(500m, usage.SpentPln);
    }

    [Fact]
    public async Task ReadMonthlyAsyncIgnoresIncome()
    {
        var budget = SeedBudget(100000L);

        _financeReader.Entries.AddRange(
        [
            new EntryRow(new DateOnly(2027, 1, 5),
            budget.CategoryId, "Food", EntryKind.Expense, 30000L),

        new EntryRow(new DateOnly(2027, 1, 10),
            budget.CategoryId, "Food", EntryKind.Income, 50000L)
        ]);

        var result = await _service.ReadMonthlyAsync(
            new DateOnly(2027, 1, 1),
            CancellationToken.None);

        var usage = Assert.Single(result);

        Assert.Equal(300m, usage.SpentPln);
        Assert.Equal(30m, usage.UsagePercent);
    }

    [Fact]
    public async Task ReadMonthlyAsyncReturnsZeroForBudgetWithoutExpenses()
    {
        var budget = SeedBudget(100000L);

        var result = await _service.ReadMonthlyAsync(
            new DateOnly(2027, 1, 1),
            CancellationToken.None);

        var usage = Assert.Single(result);

        Assert.Equal(budget.Id, usage.Id);
        Assert.Equal(0m, usage.SpentPln);
        Assert.Equal(1000m, usage.RemainingPln);
        Assert.Equal(0m, usage.ExceededPln);
        Assert.Equal(0m, usage.UsagePercent);
        Assert.Equal(BudgetUsageStatus.WithinLimit, usage.Status);
    }

    [Fact]
    public async Task ReadMonthlyAsyncReturnsEmptyListWhenNoBudgetsExist()
    {
        SeedBudget(100000L);

        var result = await _service.ReadMonthlyAsync(
            new DateOnly(2027, 2, 1),
            CancellationToken.None);

        Assert.Empty(result);
    }
}