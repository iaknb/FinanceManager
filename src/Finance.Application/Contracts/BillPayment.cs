namespace Finance.Application.Contracts;

public record BillPayment(
    PaymentKey Key,
    Guid AccountId,
    Guid CategoryId,
    long AmountMinor,
    DateOnly PaidOn,
    decimal? ManualRate);
