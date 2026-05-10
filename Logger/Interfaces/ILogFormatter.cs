using Logger.Models;

namespace Logger.Interfaces;

public interface ILogFormatter
{
    string Format(LogMessage message);
    void SetPattern(string pattern);
    string GetPattern();
    void SetDateFormat(string dateFormat);
}
