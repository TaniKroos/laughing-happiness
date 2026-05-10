using Logger.Interfaces;
using Logger.Models;
using Logger.Formatters;

namespace Logger.Appenders;

public class DBAppender : ILogAppender
{
    private LogLevel _level = LogLevel.Debug;
    private ILogFormatter _formatter = new DetailedFormatter();
    private readonly List<string> _logStore = new();
    private readonly object _lock = new();

    public void Append(LogMessage message)
    {
        var formatted = _formatter.Format(message);
        lock (_lock)
        {
            _logStore.Add(formatted);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"[DB] Stored: {formatted}");
            Console.ResetColor();
        }
    }

    public void SetLevel(LogLevel level) => _level = level;
    public LogLevel GetLevel() => _level;
    public bool IsEnabled(LogLevel level) => level.IsGreaterOrEqual(_level);
    public void SetFormatter(ILogFormatter formatter) => _formatter = formatter;
    public ILogFormatter GetFormatter() => _formatter;

    public List<string> GetLogs()
    {
        lock (_lock) { return new List<string>(_logStore); }
    }
}
