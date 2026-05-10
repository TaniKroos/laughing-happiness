using Logger.Interfaces;
using Logger.Models;
using Logger.Formatters;

namespace Logger.Appenders;

public class FileAppender : ILogAppender, IDisposable
{
    private LogLevel _level = LogLevel.Debug;
    private ILogFormatter _formatter = new SimpleFormatter();
    private readonly string _filePath;
    private readonly object _lock = new();
    private StreamWriter? _writer;

    public FileAppender(string filePath)
    {
        _filePath = filePath;
        var dir = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);
        _writer = new StreamWriter(File.Open(_filePath, FileMode.Append, FileAccess.Write, FileShare.Read))
        {
            AutoFlush = true
        };
    }

    public void Append(LogMessage message)
    {
        var formatted = _formatter.Format(message);
        lock (_lock)
        {
            _writer?.WriteLine(formatted);
        }
    }

    public void SetLevel(LogLevel level) => _level = level;
    public LogLevel GetLevel() => _level;
    public bool IsEnabled(LogLevel level) => level.IsGreaterOrEqual(_level);
    public void SetFormatter(ILogFormatter formatter) => _formatter = formatter;
    public ILogFormatter GetFormatter() => _formatter;

    public void Dispose()
    {
        lock (_lock)
        {
            _writer?.Dispose();
            _writer = null;
        }
    }
}
