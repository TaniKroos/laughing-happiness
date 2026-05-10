using Logger.Models;

namespace Logger.Interfaces;

public interface ILogFilter
{
    bool ShouldLog(LogMessage message);
    void SetLevel(LogLevel level);
    LogLevel GetLevel();
}
