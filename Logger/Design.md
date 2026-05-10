# Step 1 Functional Requirements

## 1 Log Levels with Priority System 
- Support 5 log levels: Debug, info, warn, error, fatal
- Each level has a priority 1 - 5
- Only log messages with priority >= configured level 

## 2 Log message structure
- each log message contains timestamp, level, message and optional source
- 

## 3 Multiple output Destination
- Console
- File
- DB
- same log can go to multiple destination

## 4 Configuration system
- set log level
- choose output destinatin
- configure formatting rules
- simple config without complex filtering


## 5 Thread safety 
- multiple threads can log simultaneously without data corruption 
- No lost or mixed up log messages 
- thread safe operations

## 6 Extensibility 
- easy to add new output destination 
- easy to add new log levels 
- easy to add custom formatting

## 7 Message formatting 
- customise how log messages appear in o/p
- control timestamp format
Different format for different destinations 


## ---------------------------------------------------------

# NFR

- Thread safety
- Performance
- Extensibility 
- Configurability
- Memory Efficiency 

## ---------------------------------------------------------


# Edge Cases 
- Multiple threads logging simultaneusly 
- Invalid log levels
- File system full during logging 
- DB connection failure during logging




# Step 2 Identify Identities


## Log Level 
    Enum: Debug, Info, Warn, Error, Fatal
    priority: int (for comparison)
    isGreaterorEqual (logLevel other): boolean

## LogMessage
    timestamp: Timestamp
    level: LogLevel
    message: String
    source: String

## LogConfiguration
    rootLevel: LogLevel 



# Step 3 Interaction Flow

## Basc loggng flow:
    Application creates log Message -> logger process message 
    -> If a message passes level check -> Logger sends to o/p destination
    -> Each dest writes the message

## Config Flw (Real Time)
    Application sets logConfig -> Logger updates its settings
    -> All futures logs follow new config

## Multi Threaded flow 
    Multiple threads create log messages simultaneously -> 
    Thread safe logger process each req -> Each dest handle concurrent writes safely

## Formatting flow 
    Log Message reach dest -> Dest format message -> 
    formatted message written to output
    

# Step 4 Define class structures and relationships


## Core Interfaces

1. Logger
    - void Debug(String message)
    - ...
    - void fatal(String message)
    - void log(Loglevel, message)
    - void setLevel(LogLevel)
    - void addAppender(LogAppender)
    - void addFilter(LogFilter)
    - void removeFilter(LogFilter)
    - List<LogAppender> getApenders()
    - List<LogFilter> getFilters()

2. LogAppender
    - void append(LogMessage)
    - void setLevel(LogLevel)
    - LogLevel getLevel()
    - boolean isEnabled(ogLevel)
    - void setFormatter(LogFormatter)
    - LogFormatter getFormatter()


3. LogFormatter
    - String Format(LogMessage message)
    - void setPattern(String pattern)
    - String getPattern()
    - void setDateFormat(String dateFormat)
 
4. LogFilter
    - boolean shouldLog(LogMessage)
    - void setLevel(LogLevel)
    - LogLevel getlevel()



## Implementation Classes

1. ConsoleAppender implements LogAppender
2. FileAppender implements LogAppender
3. DBAppender implements LogAppender

4. SimpleFormatter implements LogFormatter
5. DetailedFormatter implements LogFormatter

6. LogLevelFilter implements LogFilter
7. SourceFilter implements LogFilter

## Core Classes

1. LogLevel
    - Enum with Priority values
    - isGreaterorEqual(LogLevel)

2. LogMessage
    - Immutable data class
    - Builder pattern for construction 



# Step 5 Core Use Cases and methods

1. Application calls logger.info("message") ->
    LoggerImpl.Log(LogLevel.INFO, "message") -> LogMessage.Builder().level(INFO).message("message").build() -> Check level.isGreaterOrEqual(loggerLevel) -> 
    For each appender: appender.isEnabled(level) -> appender.append(LogMessage) -> appender.getFormatter().format(logMessage) -> Write formatted message


# Step 6 Discuss OOPs and design patterns

# Step 7 Dscuss Edge cases

# Step 8 Class Diagrams 