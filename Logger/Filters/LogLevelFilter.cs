using Logger.Interfaces;
using Logger.Models;

namespace Logger.Filters;

public class LogLevelFilter : ILogFilter
{
    private LogLevel _level;

    public LogLevelFilter(LogLevel level)
    {
        _level = level;
    }

    public bool ShouldLog(LogMessage message) => message.Level.IsGreaterOrEqual(_level);
    public void SetLevel(LogLevel level) => _level = level;
    public LogLevel GetLevel() => _level;
}
