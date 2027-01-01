using Finance.Application.Budgets;
using Finance.Application.Contracts;
using Finance.Application.Exceptions;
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
}