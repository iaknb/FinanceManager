using Finance.Domain;
using Finance.Domain.Exceptions;

namespace Finance.Tests.Domain;

public class MonthPeriodTests
{
    [Fact]
    public void DecemberEndsAtTheStartOfTheNextYear()
    {
        var december = new MonthPeriod(new DateOnly(2026, 12, 15));

        Assert.Equal(new DateOnly(2026, 12, 1), december.Start);
        Assert.Equal(new DateOnly(2027, 1, 1), december.EndExclusive);
    }

    [Theory]
    [InlineData(2027, 2, 31, 28)]
    [InlineData(2028, 2, 31, 29)]
    [InlineData(2027, 4, 31, 30)]
    [InlineData(2027, 5, 15, 15)]
    [InlineData(2027, 1, 1, 1)]
    public void DueDateUsesTheRequestedDayOrTheLastDayOfTheMonth(
        int year, int month, int requestedDay, int expectedDay)
    {
        var period = new MonthPeriod(new DateOnly(year, month, 1));

        Assert.Equal(new DateOnly(year, month, expectedDay), period.DueDate(requestedDay));
    }

    [Fact]
    public void TheMarchPaymentReturnsToTheOriginalDayAfterFebruary()
    {
        var february = new MonthPeriod(new DateOnly(2027, 2, 1));
        var march = new MonthPeriod(february.EndExclusive);

        Assert.Equal(new DateOnly(2027, 2, 28), february.DueDate(31));
        Assert.Equal(new DateOnly(2027, 3, 31), march.DueDate(31));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(32)]
    public void DueDateRejectsInvalidDays(int day)
    {
        var period = new MonthPeriod(new DateOnly(2027, 1, 1));

        Assert.Throws<DomainValidationException>(() => period.DueDate(day));
    }
}
