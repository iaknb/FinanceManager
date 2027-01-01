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
}