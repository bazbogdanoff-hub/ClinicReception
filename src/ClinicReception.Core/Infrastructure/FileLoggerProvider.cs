using System.Globalization;
using Microsoft.Extensions.Logging;

namespace ClinicReception.Core.Infrastructure;

/// <summary>Журнал у файл: час | рівень | клас | повідомлення.</summary>
public sealed class FileLoggerProvider : ILoggerProvider
{
    private readonly string _path;

    private readonly TimeProvider _clock;

    private readonly object _gate = new();

    /// <summary>Створює журнал.</summary>
    /// <param name="path">Шлях до файлу.</param>
    /// <param name="clock">Годинник.</param>
    public FileLoggerProvider(string path, TimeProvider clock)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentNullException.ThrowIfNull(clock);
        _path = path;
        _clock = clock;
    }

    /// <inheritdoc />
    public ILogger CreateLogger(string categoryName)
    {
        ArgumentNullException.ThrowIfNull(categoryName);
        return new FileLogger(this, categoryName);
    }

    /// <summary>Нічого не тримає відкритим.</summary>
    public void Dispose()
    {
    }

    private void Write(LogLevel level, string category, string message)
    {
        string time = _clock.GetLocalNow()
            .ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        lock (_gate)
        {
            try
            {
                File.AppendAllText(
                    _path,
                    $"{time}|{level}|{category}|{message}{Environment.NewLine}");
            }
            catch (IOException ex)
            {
                // Збій журналу не повинен зупиняти реєстратуру.
                Console.Error.WriteLine($"Журнал недоступний: {ex.Message}");
            }
        }
    }

    private sealed class FileLogger : ILogger
    {
        private readonly FileLoggerProvider _owner;

        private readonly string _category;

        public FileLogger(FileLoggerProvider owner, string category)
        {
            _owner = owner;
            _category = category[(category.LastIndexOf('.') + 1)..];
        }

        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => logLevel >= LogLevel.Information;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel))
            {
                return;
            }

            string error = exception is null ? string.Empty : $" {exception.GetType().Name}";
            _owner.Write(logLevel, _category, formatter(state, exception) + error);
        }
    }
}
