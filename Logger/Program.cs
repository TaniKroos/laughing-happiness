using Logger.Appenders;
using Logger.Core;
using Logger.Filters;
using Logger.Formatters;
using Logger.Models;

var logger = new LoggerImpl();

var consoleAppender = new ConsoleAppender();
consoleAppender.SetFormatter(new DetailedFormatter());
logger.AddAppender(consoleAppender);

var fileAppender = new FileAppender("logs/app.log");
fileAppender.SetFormatter(new SimpleFormatter());
logger.AddAppender(fileAppender);

logger.AddFilter(new LogLevelFilter(LogLevel.Debug));

Console.WriteLine("=== Single-threaded Logging Demo ===");
logger.Info("Application started");
logger.Debug("Loading configuration...", "ConfigService");
logger.Warn("Configuration file not found, using defaults", "ConfigService");
logger.Error("Failed to connect to database", "DatabaseService");
logger.Fatal("System crashed due to unrecoverable error");

Console.WriteLine("\n=== Multi-threaded Logging Demo ===");
var tasks = new Task[5];
for (int i = 0; i < 5; i++)
{
    var threadId = i;
    tasks[i] = Task.Run(() =>
    {
        var rng = new Random();
        for (int j = 0; j < 3; j++)
        {
            var level = (LogLevel)rng.Next(1, 6);
            logger.Log(level, $"Thread {threadId}: Operation {j}", $"Thread-{threadId}");
            Thread.Sleep(rng.Next(50, 200));
        }
    });
}
Task.WaitAll(tasks);

Console.WriteLine("\n=== Real-time Config Change Demo ===");
logger.SetLevel(LogLevel.Error);
Console.WriteLine("Log level changed to ERROR — only Error and Fatal appear:");
logger.Debug("should NOT appear");
logger.Info("should NOT appear");
logger.Warn("should NOT appear");
logger.Error("should appear");
logger.Fatal("should appear");
logger.SetLevel(LogLevel.Debug);

Console.WriteLine("\n=== Custom Formatter Demo ===");
consoleAppender.SetFormatter(new SimpleFormatter());
logger.Info("Now using SimpleFormatter on console");

Console.WriteLine("\n=== DB Appender Demo ===");
var dbAppender = new DBAppender();
dbAppender.SetFormatter(new DetailedFormatter());
logger.AddAppender(dbAppender);
logger.Info("This message goes to Console, File, AND simulated DB");

fileAppender.Dispose();
Console.WriteLine("\nDemo complete. Check logs/app.log for file output.");
