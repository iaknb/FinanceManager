using Finance.Domain.Exceptions;
using Finance.Domain.Ledger;
using Xunit;

namespace Finance.Tests.Domain;

public sealed class LedgerDomainTests
{
    [Fact]
    public void ConvertToPlnGrosz_RoundsExampleFromSpecCorrectly()
    {
        var amountMinor = MoneyMath.ToPositiveMinorUnits(10m);

        var plnAtNbpRate = MoneyMath.ConvertToPlnGrosz(amountMinor, 4.2782m);
        var plnAtManualRate = MoneyMath.ConvertToPlnGrosz(amountMinor, 4.30m);

        Assert.Equal(4278, plnAtNbpRate);
        Assert.Equal(4300, plnAtManualRate);
    }

    [Fact]
    public void Account_RejectsEmptyNameOrNegativeOpeningBalance()
    {
        Assert.Throws<DomainValidationException>(() => new Account("   ", Currency.PLN, 0));
        Assert.Throws<DomainValidationException>(() => new Account("Bank", Currency.PLN, -1));
    }

    [Fact]
    public void Category_RenameAndArchive_PreservesKindAndHistoryFlag()
    {
        var category = new Category("Jedzenie", LedgerEntryKind.Expense);

        category.Rename("  Zakupy spożywcze ");
        category.Archive();

        Assert.Equal("Zakupy spożywcze", category.Name);
        Assert.Equal(LedgerEntryKind.Expense, category.Kind);
        Assert.True(category.IsArchived);
    }

    [Fact]
    public void Transaction_UpdateDateAndRate_RecalculatesPlnGrosz()
    {
        var tx = new Transaction(
            accountId: Guid.NewGuid(),
            categoryId: Guid.NewGuid(),
            kind: LedgerEntryKind.Expense,
            amountMinor: 1000,
            date: new DateOnly(2027, 3, 31),
            description: "Subskrypcja",
            exchangeRate: 4.2782m,
            exchangeRateDate: new DateOnly(2027, 3, 31),
            exchangeRateSource: ExchangeRateSource.NbpTableA);

        Assert.Equal(4278, tx.AmountPlnGrosz);

        tx.Update(
            tx.AccountId,
            tx.CategoryId,
            tx.Kind,
            tx.AmountMinor,
            new DateOnly(2027, 4, 1),
            tx.Description,
            4.30m,
            new DateOnly(2027, 4, 1),
            ExchangeRateSource.Manual);

        Assert.Equal(new DateOnly(2027, 4, 1), tx.Date);
        Assert.Equal(4300, tx.AmountPlnGrosz);
        Assert.Equal(ExchangeRateSource.Manual, tx.ExchangeRateSource);
    }

    [Fact]
    public void Transfer_RejectsSameSourceAndDestinationAccount()
    {
        var accountId = Guid.NewGuid();

        Assert.Throws<DomainValidationException>(() =>
            new Transfer(accountId, accountId, 20000, 20000, new DateOnly(2027, 4, 1)));
    }
}