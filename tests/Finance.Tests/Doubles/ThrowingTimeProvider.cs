namespace Finance.Tests.Doubles;

internal sealed class ThrowingTimeProvider : TimeProvider
{
    private readonly Exception _exception;

    public ThrowingTimeProvider(Exception exception)
    {
        _exception = exception;
    }

    public override DateTimeOffset GetUtcNow()
    {
        throw _exception;
    }
}