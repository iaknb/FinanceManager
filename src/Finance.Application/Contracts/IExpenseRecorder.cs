namespace Finance.Application.Contracts;

public interface IExpenseRecorder
{
    Task<Guid> RecordAsync(BillPayment payment, CancellationToken ct);
}
