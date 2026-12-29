namespace Finance.Domain;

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
        ArgumentOutOfRangeException.ThrowIfLessThan(day, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(day, 31);

        int daysInMonth = DateTime.DaysInMonth(Start.Year, Start.Month);
        return new DateOnly(Start.Year, Start.Month, Math.Min(day, daysInMonth));
    }
}
