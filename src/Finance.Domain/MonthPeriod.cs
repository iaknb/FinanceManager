namespace Finance.Domain;

using Finance.Domain.Exceptions;

public sealed class MonthPeriod
{
    public DateOnly Start { get; }
    public DateOnly EndExclusive { get; }

    public MonthPeriod(DateOnly date)
    {
        Start = new DateOnly(date.Year, date.Month, 1);
        EndExclusive = Start.AddMonths(1);
    }

    public DateOnly DueDate(int day)
    {
        if (day < 1 || day > 31)
        {
            throw new DomainValidationException("Dzien platnosci nie miesci sie w zakresie 1-31");
        }

        int daysInMonth = DateTime.DaysInMonth(Start.Year, Start.Month);
        return new DateOnly(Start.Year, Start.Month, Math.Min(day, daysInMonth));
    }
}
