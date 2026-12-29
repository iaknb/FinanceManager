using Finance.Application.Contracts;

namespace Finance.Tests.Doubles;

internal sealed class FakeExpenseRecorder : IExpenseRecorder
{
    public Dictionary<Guid, BillPayment> Payments { get; } = [];

    public Task<Guid> RecordAsync(BillPayment payment, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        var id = Guid.NewGuid();
        Payments.Add(id, payment);
        return Task.FromResult(id);
    }
}
