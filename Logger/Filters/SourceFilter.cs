using Logger.Interfaces;
using Logger.Models;

namespace Logger.Filters;

public class SourceFilter : ILogFilter
{
    private readonly string _source;

    public SourceFilter(string source)
    {
        _source = source;
    }

    public bool ShouldLog(LogMessage message) => message.Source == _source;
    public void SetLevel(LogLevel level) { }
    public LogLevel GetLevel() => LogLevel.Debug;
}
