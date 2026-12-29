namespace Finance.Application.Contracts;

public record EntryRow(
    DateOnly Date,
    Guid CategoryId,
    string CategoryName,
    EntryKind Kind,
    long AmountPlnGrosz);
