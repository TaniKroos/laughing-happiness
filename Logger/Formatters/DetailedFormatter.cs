using Logger.Interfaces;
using Logger.Models;

namespace Logger.Formatters;

public class DetailedFormatter : ILogFormatter
{
    private string _pattern = "{timestamp} [{level}] [{source}] {message}";
    private string _dateFormat = "yyyy-MM-dd HH:mm:ss.fff";

    public string Format(LogMessage message)
    {
        return _pattern
            .Replace("{timestamp}", message.Timestamp.ToString(_dateFormat))
            .Replace("{level}", message.Level.ToString().ToUpper())
            .Replace("{message}", message.Message)
            .Replace("{source}", message.Source ?? "N/A");
    }

    public void SetPattern(string pattern) => _pattern = pattern;
    public string GetPattern() => _pattern;
    public void SetDateFormat(string dateFormat) => _dateFormat = dateFormat;
}
