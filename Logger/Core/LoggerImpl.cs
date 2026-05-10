using Logger.Interfaces;
using Logger.Models;

namespace Logger.Core;

public class LoggerImpl : ILogger
{
    private LogLevel _level = LogLevel.Debug;
    private readonly List<ILogAppender> _appenders = new();
    private readonly List<ILogFilter> _filters = new();
    private readonly object _lock = new();

    public void Debug(string message, string? source = null) => Log(LogLevel.Debug, message, source);
    public void Info(string message, string? source = null) => Log(LogLevel.Info, message, source);
    public void Warn(string message, string? source = null) => Log(LogLevel.Warn, message, source);
    public void Error(string message, string? source = null) => Log(LogLevel.Error, message, source);
    public void Fatal(string message, string? source = null) => Log(LogLevel.Fatal, message, source);

    public void Log(LogLevel level, string message, string? source = null)
    {
        if (!level.IsGreaterOrEqual(_level)) return;

        var logMessage = new LogMessage.Builder()
            .SetLevel(level)
            .SetMessage(message)
            .SetSource(source)
            .Build();

        List<ILogAppender> appendersSnapshot;
        List<ILogFilter> filtersSnapshot;

        lock (_lock)
        {
            appendersSnapshot = new List<ILogAppender>(_appenders);
            filtersSnapshot = new List<ILogFilter>(_filters);
        }

        foreach (var filter in filtersSnapshot)
        {
            if (!filter.ShouldLog(logMessage))
                return;
        }

        foreach (var appender in appendersSnapshot)
        {
            if (appender.IsEnabled(level))
            {
                appender.Append(logMessage);
            }
        }
    }

    public void SetLevel(LogLevel level)
    {
        lock (_lock) { _level = level; }
    }

    public void AddAppender(ILogAppender appender)
    {
        lock (_lock) { _appenders.Add(appender); }
    }

    public void AddFilter(ILogFilter filter)
    {
        lock (_lock) { _filters.Add(filter); }
    }

    public void RemoveFilter(ILogFilter filter)
    {
        lock (_lock) { _filters.Remove(filter); }
    }

    public List<ILogAppender> GetAppenders()
    {
        lock (_lock) { return new List<ILogAppender>(_appenders); }
    }

    public List<ILogFilter> GetFilters()
    {
        lock (_lock) { return new List<ILogFilter>(_filters); }
    }
}
