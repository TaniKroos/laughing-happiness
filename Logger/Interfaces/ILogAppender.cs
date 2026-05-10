using Logger.Models;

namespace Logger.Interfaces;

public interface ILogAppender
{
    void Append(LogMessage message);
    void SetLevel(LogLevel level);
    LogLevel GetLevel();
    bool IsEnabled(LogLevel level);
    void SetFormatter(ILogFormatter formatter);
    ILogFormatter GetFormatter();
}
