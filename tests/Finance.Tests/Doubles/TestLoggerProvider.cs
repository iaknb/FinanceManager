using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace Finance.Tests.Doubles;

internal sealed record CapturedLog(
    string Category,
    LogLevel Level,
    string Message,
    Exception? Exception,
    IReadOnlyList<KeyValuePair<string, object?>> Properties);

internal sealed class TestLoggerProvider : ILoggerProvider
{
    private readonly ConcurrentQueue<CapturedLog> _entries = new();
    public IReadOnlyCollection<CapturedLog> Entries =>  _entries.ToArray();

    public ILogger CreateLogger(string categoryName)
    {
        return new TestLogger(categoryName, _entries);
    }

    public void Dispose()
    {
    }

    private sealed class TestLogger : ILogger
    {
        private readonly string _category;
        private readonly ConcurrentQueue<CapturedLog> _entries;

        public TestLogger(
            string category,
            ConcurrentQueue<CapturedLog> entries)
        {
            _category = category;
            _entries = entries;
        }

        public bool IsEnabled(LogLevel logLevel)
        {
            return logLevel != LogLevel.None;
        }

        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull
        {
            return null;
        }

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel))
                return;

            var properties = state is IEnumerable<KeyValuePair<string, object?>> values
                    ? values.ToArray()
                    : Array.Empty<KeyValuePair<string, object?>>();

            _entries.Enqueue(new CapturedLog(
                _category,
                logLevel,
                formatter(state, exception),
                exception,
                properties));
        }
    }
}