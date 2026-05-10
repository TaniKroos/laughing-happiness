using Logger.Models;

namespace Logger.Interfaces;

public interface ILogger
{
    void Debug(string message, string? source = null);
    void Info(string message, string? source = null);
    void Warn(string message, string? source = null);
    void Error(string message, string? source = null);
    void Fatal(string message, string? source = null);
    void Log(LogLevel level, string message, string? source = null);
    void SetLevel(LogLevel level);
    void AddAppender(ILogAppender appender);
    void AddFilter(ILogFilter filter);
    void RemoveFilter(ILogFilter filter);
    List<ILogAppender> GetAppenders();
    List<ILogFilter> GetFilters();
}
