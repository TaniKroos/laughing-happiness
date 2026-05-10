using Logger.Interfaces;
using Logger.Models;
using Logger.Formatters;

namespace Logger.Appenders;

public class ConsoleAppender : ILogAppender
{
    private LogLevel _level = LogLevel.Debug;
    private ILogFormatter _formatter = new SimpleFormatter();
    private readonly object _lock = new();

    public void Append(LogMessage message)
    {
        var formatted = _formatter.Format(message);
        lock (_lock)
        {
            var color = message.Level switch
            {
                LogLevel.Error => ConsoleColor.Red,
                LogLevel.Fatal => ConsoleColor.DarkRed,
                LogLevel.Warn => ConsoleColor.Yellow,
                LogLevel.Info => ConsoleColor.Green,
                LogLevel.Debug => ConsoleColor.Gray,
                _ => ConsoleColor.White
            };
            Console.ForegroundColor = color;
            Console.WriteLine(formatted);
            Console.ResetColor();
        }
    }

    public void SetLevel(LogLevel level) => _level = level;
    public LogLevel GetLevel() => _level;
    public bool IsEnabled(LogLevel level) => level.IsGreaterOrEqual(_level);
    public void SetFormatter(ILogFormatter formatter) => _formatter = formatter;
    public ILogFormatter GetFormatter() => _formatter;
}
