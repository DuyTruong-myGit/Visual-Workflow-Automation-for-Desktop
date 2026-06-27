using System;
using Microsoft.Extensions.Logging;

namespace FlowClick.UI.Logging
{
    public interface IObservableLogSink
    {
        event Action<LogEntry>? LogReceived;
        void Log(string message, string level);
    }

    public record LogEntry(DateTime Timestamp, string Level, string Message);

    public class ObservableLogSink : IObservableLogSink
    {
        public event Action<LogEntry>? LogReceived;

        public void Log(string message, string level)
        {
            LogReceived?.Invoke(new LogEntry(DateTime.Now, level, message));
        }
    }

    public class ObservableLoggerProvider : ILoggerProvider
    {
        private readonly IObservableLogSink _sink;

        public ObservableLoggerProvider(IObservableLogSink sink)
        {
            _sink = sink;
        }

        public ILogger CreateLogger(string categoryName)
        {
            return new ObservableLogger(_sink, categoryName);
        }

        public void Dispose() { }

        private class ObservableLogger : ILogger
        {
            private readonly IObservableLogSink _sink;
            private readonly string _categoryName;

            public ObservableLogger(IObservableLogSink sink, string categoryName)
            {
                _sink = sink;
                _categoryName = categoryName;
            }

            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

            public bool IsEnabled(LogLevel logLevel) => true;

            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            {
                var message = formatter(state, exception);
                if (exception != null)
                {
                    message += Environment.NewLine + exception.ToString();
                }

                string shortCategory = _categoryName;
                int lastDot = _categoryName.LastIndexOf('.');
                if (lastDot >= 0 && lastDot < _categoryName.Length - 1)
                {
                    shortCategory = _categoryName.Substring(lastDot + 1);
                }

                _sink.Log($"[{shortCategory}] {message}", logLevel.ToString());
            }
        }
    }
}
