using Logger.Interfaces;
using Logger.Models;

namespace Logger.Formatters;

public class SimpleFormatter : ILogFormatter
{
    private string _pattern = "{timestamp} [{level}] {message}";
    private string _dateFormat = "yyyy-MM-dd HH:mm:ss";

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
