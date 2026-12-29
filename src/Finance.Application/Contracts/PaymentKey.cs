namespace Finance.Application.Contracts;

public record PaymentKey(Guid BillId, DateOnly PeriodStart);
