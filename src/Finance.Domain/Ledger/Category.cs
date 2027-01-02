using Finance.Domain.Exceptions;

namespace Finance.Domain.Ledger;

public sealed class Category
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public LedgerEntryKind Kind { get; private set; }
    public bool IsArchived { get; private set; }

    private Category() { }

    public Category(string name, LedgerEntryKind kind)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainValidationException("Nazwa kategorii nie może być pusta.");

        Id = Guid.NewGuid();
        Name = name.Trim();
        Kind = kind;
        IsArchived = false;
    }

    public void Rename(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new DomainValidationException("Nazwa kategorii nie może być pusta.");

        Name = newName.Trim();
    }

    public void Archive() => IsArchived = true;
}