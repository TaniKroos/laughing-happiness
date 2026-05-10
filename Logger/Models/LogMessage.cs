namespace Logger.Models;

public class LogMessage
{
    public DateTime Timestamp { get; }
    public LogLevel Level { get; }
    public string Message { get; }
    public string? Source { get; }

    private LogMessage(DateTime timestamp, LogLevel level, string message, string? source)
    {
        Timestamp = timestamp;
        Level = level;
        Message = message;
        Source = source;
    }

    public class Builder
    {
        private DateTime _timestamp = DateTime.Now;
        private LogLevel _level;
        private string _message = string.Empty;
        private string? _source;

        public Builder SetTimestamp(DateTime timestamp) { _timestamp = timestamp; return this; }
        public Builder SetLevel(LogLevel level) { _level = level; return this; }
        public Builder SetMessage(string message) { _message = message; return this; }
        public Builder SetSource(string? source) { _source = source; return this; }

        public LogMessage Build()
        {
            return new LogMessage(_timestamp, _level, _message, _source);
        }
    }
}
