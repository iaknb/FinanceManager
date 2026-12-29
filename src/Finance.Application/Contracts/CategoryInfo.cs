namespace Finance.Application.Contracts;

public record CategoryInfo(Guid Id, EntryKind Kind, bool IsArchived);
