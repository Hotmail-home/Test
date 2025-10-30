using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace AtomicLinguisticSystem.Utils
{
    /// <summary>
    /// Professional comprehensive logging system for the Atomic Linguistic System
    /// Provides thread-safe, high-performance logging with multiple output targets
    /// </summary>
    public sealed class Logger : IDisposable
    {
        #region Constants

        private const int MAX_LOG_ENTRIES = 50000;
        private const int MAX_FILE_SIZE_MB = 100;
        private const int DEFAULT_BUFFER_SIZE = 8192;
        private const int FLUSH_INTERVAL_MS = 5000;

        #endregion

        #region Private Fields

        private readonly string _logDirectory;
        private readonly string _logFilePath;
        private readonly List<LogEntry> _logs;
        private readonly Queue<LogEntry> _writeQueue;
        private readonly object _lockObject = new object();
        private readonly Timer _flushTimer;
        private readonly SemaphoreSlim _writeSemaphore;

        private LogLevel _minLogLevel;
        private bool _enableFileLogging;
        private bool _enableConsoleLogging;
        private bool _isDisposed;
        private int _currentBufferSize;

        private static readonly Lazy<Logger> _instance = new Lazy<Logger>(() => new Logger());

        #endregion

        #region Events

        /// <summary>
        /// Occurs when a new log entry is added
        /// </summary>
        public event EventHandler<LogEntryEventArgs> LogAdded;

        #endregion

        #region Constructor

        /// <summary>
        /// Initialize the Logger with specified configuration
        /// </summary>
        /// <param name="logDirectory">Directory for log files</param>
        /// <param name="minLogLevel">Minimum log level to record</param>
        /// <param name="enableFileLogging">Enable file logging</param>
        /// <param name="enableConsoleLogging">Enable console logging</param>
        public Logger(
            string logDirectory = "Logs",
            LogLevel minLogLevel = LogLevel.Information,
            bool enableFileLogging = true,
            bool enableConsoleLogging = false)
        {
            _logDirectory = logDirectory;
            _minLogLevel = minLogLevel;
            _enableFileLogging = enableFileLogging;
            _enableConsoleLogging = enableConsoleLogging;

            _logs = new List<LogEntry>();
            _writeQueue = new Queue<LogEntry>();
            _writeSemaphore = new SemaphoreSlim(1, 1);

            // Generate unique log file path
            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            _logFilePath = Path.Combine(_logDirectory, $"als_log_{timestamp}.log");

            // Initialize flush timer
            _flushTimer = new Timer(FlushLogs, null, FLUSH_INTERVAL_MS, FLUSH_INTERVAL_MS);

            // Ensure log directory exists
            EnsureLogDirectoryExists();

            // Load existing logs if file exists
            if (_enableFileLogging)
            {
                LoadExistingLogs();
            }

            // Log initialization
            LogInformation("Logger", $"Logger initialized. Log file: {_logFilePath}");
        }

        #endregion

        #region Public Properties

        /// <summary>
        /// Gets the singleton instance of the Logger
        /// </summary>
        public static Logger Instance => _instance.Value;

        /// <summary>
        /// Gets the current minimum log level
        /// </summary>
        public LogLevel MinLogLevel => _minLogLevel;

        /// <summary>
        /// Gets the log file path
        /// </summary>
        public string LogFilePath => _logFilePath;

        /// <summary>
        /// Gets the log directory
        /// </summary>
        public string LogDirectory => _logDirectory;

        /// <summary>
        /// Gets the total number of log entries
        /// </summary>
        public int LogCount
        {
            get
            {
                lock (_lockObject)
                {
                    return _logs.Count;
                }
            }
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Log a message with specified level and source
        /// </summary>
        /// <param name="level">Log level</param>
        /// <param name="source">Source of the log entry</param>
        /// <param name="message">Log message</param>
        /// <param name="exception">Optional exception to log</param>
        public void Log(LogLevel level, string source, string message, Exception exception = null)
        {
            if (level < _minLogLevel)
                return;

            var entry = new LogEntry
            {
                Timestamp = DateTime.Now,
                Level = level,
                Source = source ?? "Unknown",
                Message = message ?? string.Empty,
                Exception = exception,
                ThreadId = Thread.CurrentThread.ManagedThreadId
            };

            lock (_lockObject)
            {
                _logs.Add(entry);

                // Trim logs if too many entries
                if (_logs.Count > MAX_LOG_ENTRIES)
                {
                    var entriesToRemove = _logs.Count - MAX_LOG_ENTRIES;
                    _logs.RemoveRange(0, entriesToRemove);
                }

                // Add to write queue
                if (_enableFileLogging)
                {
                    _writeQueue.Enqueue(entry);
                    _currentBufferSize++;
                }
            }

            // Console output
            if (_enableConsoleLogging)
            {
                WriteToConsole(entry);
            }

            // Raise event
            LogAdded?.Invoke(this, new LogEntryEventArgs(entry));

            // Auto-flush if buffer is full
            if (_currentBufferSize >= DEFAULT_BUFFER_SIZE)
            {
                Task.Run(() => FlushLogs(null));
            }
        }

        /// <summary>
        /// Log trace message
        /// </summary>
        /// <param name="source">Source of the log entry</param>
        /// <param name="message">Log message</param>
        public void LogTrace(string source, string message)
        {
            Log(LogLevel.Trace, source, message);
        }

        /// <summary>
        /// Log debug message
        /// </summary>
        /// <param name="source">Source of the log entry</param>
        /// <param name="message">Log message</param>
        public void LogDebug(string source, string message)
        {
            Log(LogLevel.Debug, source, message);
        }

        /// <summary>
        /// Log information message
        /// </summary>
        /// <param name="source">Source of the log entry</param>
        /// <param name="message">Log message</param>
        public void LogInformation(string source, string message)
        {
            Log(LogLevel.Information, source, message);
        }

        /// <summary>
        /// Log warning message
        /// </summary>
        /// <param name="source">Source of the log entry</param>
        /// <param name="message">Log message</param>
        public void LogWarning(string source, string message)
        {
            Log(LogLevel.Warning, source, message);
        }

        /// <summary>
        /// Log error message
        /// </summary>
        /// <param name="source">Source of the log entry</param>
        /// <param name="message">Log message</param>
        /// <param name="exception">Optional exception to log</param>
        public void LogError(string source, string message, Exception exception = null)
        {
            Log(LogLevel.Error, source, message, exception);
        }

        /// <summary>
        /// Log critical message
        /// </summary>
        /// <param name="source">Source of the log entry</param>
        /// <param name="message">Log message</param>
        /// <param name="exception">Optional exception to log</param>
        public void LogCritical(string source, string message, Exception exception = null)
        {
            Log(LogLevel.Critical, source, message, exception);
        }

        /// <summary>
        /// Get all log entries
        /// </summary>
        /// <returns>List of all log entries</returns>
        public List<LogEntry> GetLogs()
        {
            lock (_lockObject)
            {
                return new List<LogEntry>(_logs);
            }
        }

        /// <summary>
        /// Get log entries filtered by level
        /// </summary>
        /// <param name="level">Log level to filter by</param>
        /// <returns>Filtered log entries</returns>
        public List<LogEntry> GetLogs(LogLevel level)
        {
            lock (_lockObject)
            {
                return _logs.Where(log => log.Level == level).ToList();
            }
        }

        /// <summary>
        /// Get log entries filtered by source
        /// </summary>
        /// <param name="source">Source to filter by</param>
        /// <returns>Filtered log entries</returns>
        public List<LogEntry> GetLogs(string source)
        {
            lock (_lockObject)
            {
                return _logs.Where(log => log.Source.Equals(source, StringComparison.OrdinalIgnoreCase)).ToList();
            }
        }

        /// <summary>
        /// Get log entries in time range
        /// </summary>
        /// <param name="startTime">Start time</param>
        /// <param name="endTime">End time</param>
        /// <returns>Filtered log entries</returns>
        public List<LogEntry> GetLogs(DateTime startTime, DateTime endTime)
        {
            lock (_lockObject)
            {
                return _logs.Where(log => log.Timestamp >= startTime && log.Timestamp <= endTime).ToList();
            }
        }

        /// <summary>
        /// Get recent log entries
        /// </summary>
        /// <param name="count">Number of recent entries to get</param>
        /// <returns>Recent log entries</returns>
        public List<LogEntry> GetRecentLogs(int count = 100)
        {
            lock (_lockObject)
            {
                return _logs.Skip(Math.Max(0, _logs.Count - count)).ToList();
            }
        }

        /// <summary>
        /// Search log entries by message content
        /// </summary>
        /// <param name="searchTerm">Search term</param>
        /// <param name="caseSensitive">Whether search is case sensitive</param>
        /// <returns>Matching log entries</returns>
        public List<LogEntry> SearchLogs(string searchTerm, bool caseSensitive = false)
        {
            if (string.IsNullOrEmpty(searchTerm))
                return new List<LogEntry>();

            lock (_lockObject)
            {
                var comparison = caseSensitive ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
                return _logs.Where(log => log.Message.IndexOf(searchTerm, comparison) >= 0).ToList();
            }
        }

        /// <summary>
        /// Get log statistics
        /// </summary>
        /// <returns>Log statistics</returns>
        public LogStatistics GetStatistics()
        {
            lock (_lockObject)
            {
                var stats = new LogStatistics
                {
                    TotalLogs = _logs.Count,
                    TraceCount = _logs.Count(log => log.Level == LogLevel.Trace),
                    DebugCount = _logs.Count(log => log.Level == LogLevel.Debug),
                    InformationCount = _logs.Count(log => log.Level == LogLevel.Information),
                    WarningCount = _logs.Count(log => log.Level == LogLevel.Warning),
                    ErrorCount = _logs.Count(log => log.Level == LogLevel.Error),
                    CriticalCount = _logs.Count(log => log.Level == LogLevel.Critical)
                };

                if (_logs.Any())
                {
                    stats.OldestLog = _logs.Min(log => log.Timestamp);
                    stats.NewestLog = _logs.Max(log => log.Timestamp);
                }

                // Get source distribution
                stats.SourceDistribution = _logs.GroupBy(log => log.Source)
                                               .ToDictionary(g => g.Key, g => g.Count());

                return stats;
            }
        }

        /// <summary>
        /// Clear all log entries
        /// </summary>
        public void ClearLogs()
        {
            lock (_lockObject)
            {
                _logs.Clear();
                _writeQueue.Clear();
                _currentBufferSize = 0;
            }

            // Delete log file
            if (_enableFileLogging && File.Exists(_logFilePath))
            {
                try
                {
                    File.Delete(_logFilePath);
                }
                catch (Exception ex)
                {
                    LogError("Logger", $"Failed to delete log file: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Export logs to file
        /// </summary>
        /// <param name="filePath">Export file path</param>
        /// <param name="minLevel">Minimum log level to export</param>
        /// <param name="source">Source filter</param>
        /// <returns>True if export succeeded</returns>
        public async Task<bool> ExportLogsAsync(string filePath, LogLevel? minLevel = null, string source = null)
        {
            try
            {
                var logsToExport = GetLogs();

                if (minLevel.HasValue)
                {
                    logsToExport = logsToExport.Where(log => log.Level >= minLevel.Value).ToList();
                }

                if (!string.IsNullOrEmpty(source))
                {
                    logsToExport = logsToExport.Where(log => log.Source.Equals(source, StringComparison.OrdinalIgnoreCase)).ToList();
                }

                var exportContent = string.Join(Environment.NewLine, logsToExport.Select(FormatLogEntry));
                
                // Use synchronous file writing for .NET Framework 4.8.1 compatibility
                using (var writer = new StreamWriter(filePath, false))
                {
                    await writer.WriteAsync(exportContent);
                }

                return true;
            }
            catch (Exception ex)
            {
                LogError("Logger", $"Failed to export logs: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Set minimum log level
        /// </summary>
        /// <param name="level">New minimum log level</param>
        public void SetMinLogLevel(LogLevel level)
        {
            _minLogLevel = level;
            LogInformation("Logger", $"Minimum log level set to {level}");
        }

        /// <summary>
        /// Enable or disable file logging
        /// </summary>
        /// <param name="enable">Whether to enable file logging</param>
        public void SetFileLogging(bool enable)
        {
            _enableFileLogging = enable;
            LogInformation("Logger", $"File logging {(enable ? "enabled" : "disabled")}");
        }

        /// <summary>
        /// Enable or disable console logging
        /// </summary>
        /// <param name="enable">Whether to enable console logging</param>
        public void SetConsoleLogging(bool enable)
        {
            _enableConsoleLogging = enable;
            LogInformation("Logger", $"Console logging {(enable ? "enabled" : "disabled")}");
        }

        /// <summary>
        /// Force flush all pending logs
        /// </summary>
        public void Flush()
        {
            FlushLogs(null);
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Ensure log directory exists
        /// </summary>
        private void EnsureLogDirectoryExists()
        {
            try
            {
                if (!Directory.Exists(_logDirectory))
                {
                    Directory.CreateDirectory(_logDirectory);
                }
            }
            catch (Exception ex)
            {
                LogError("Logger", $"Failed to create log directory: {ex.Message}");
            }
        }

        /// <summary>
        /// Load existing logs from file
        /// </summary>
        private void LoadExistingLogs()
        {
            try
            {
                if (File.Exists(_logFilePath))
                {
                    var lines = File.ReadAllLines(_logFilePath);
                    foreach (var line in lines)
                    {
                        if (TryParseLogEntry(line, out var entry))
                        {
                            _logs.Add(entry);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("Logger", $"Failed to load existing logs: {ex.Message}");
            }
        }

        /// <summary>
        /// Try to parse a log entry from a line
        /// </summary>
        /// <param name="line">Log line</param>
        /// <param name="entry">Parsed entry</param>
        /// <returns>True if parsing succeeded</returns>
        private bool TryParseLogEntry(string line, out LogEntry entry)
        {
            entry = null;
            try
            {
                // Simple parsing logic - can be enhanced
                var parts = line.Split(new[] { "][" }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 4)
                {
                    entry = new LogEntry
                    {
                        Timestamp = DateTime.Parse(parts[0].TrimStart('[')),
                        Level = Enum.Parse<LogLevel>(parts[1].Trim()),
                        Source = parts[2].Trim(),
                        Message = string.Join("][", parts.Skip(3)).TrimEnd(']')
                    };
                    return true;
                }
            }
            catch
            {
                // Ignore parsing errors
            }
            return false;
        }

        /// <summary>
        /// Format log entry for file output
        /// </summary>
        /// <param name="entry">Log entry</param>
        /// <returns>Formatted string</returns>
        private string FormatLogEntry(LogEntry entry)
        {
            return $"[{entry.Timestamp:yyyy-MM-dd HH:mm:ss.fff}] [{entry.Level}] [{entry.Source}] [{entry.ThreadId}] {entry.Message}";
        }

        /// <summary>
        /// Write log entry to console
        /// </summary>
        /// <param name="entry">Log entry</param>
        private void WriteToConsole(LogEntry entry)
        {
            var color = Console.ForegroundColor;
            try
            {
                Console.ForegroundColor = GetConsoleColor(entry.Level);
                Console.WriteLine(FormatLogEntry(entry));
            }
            finally
            {
                Console.ForegroundColor = color;
            }
        }

        /// <summary>
        /// Get console color for log level
        /// </summary>
        /// <param name="level">Log level</param>
        /// <returns>Console color</returns>
        private ConsoleColor GetConsoleColor(LogLevel level)
        {
            return level switch
            {
                LogLevel.Trace => ConsoleColor.Gray,
                LogLevel.Debug => ConsoleColor.White,
                LogLevel.Information => ConsoleColor.Green,
                LogLevel.Warning => ConsoleColor.Yellow,
                LogLevel.Error => ConsoleColor.Red,
                LogLevel.Critical => ConsoleColor.Magenta,
                _ => ConsoleColor.White
            };
        }

        /// <summary>
        /// Flush pending logs to file
        /// </summary>
        /// <param name="state">Timer state</param>
        private async void FlushLogs(object state)
        {
            if (_currentBufferSize == 0)
                return;

            await _writeSemaphore.WaitAsync();
            try
            {
                var entriesToWrite = new List<LogEntry>();
                lock (_lockObject)
                {
                    while (_writeQueue.Count > 0)
                    {
                        entriesToWrite.Add(_writeQueue.Dequeue());
                    }
                    _currentBufferSize = 0;
                }

                if (entriesToWrite.Any())
                {
                    var lines = entriesToWrite.Select(FormatLogEntry);
                    
                    // Use synchronous file writing for .NET Framework 4.8.1 compatibility
                    using (var writer = new StreamWriter(_logFilePath, true))
                    {
                        foreach (var line in lines)
                        {
                            await writer.WriteLineAsync(line);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("Logger", $"Failed to flush logs: {ex.Message}");
            }
            finally
            {
                _writeSemaphore.Release();
            }
        }

        #endregion

        #region IDisposable

        /// <summary>
        /// Dispose logger resources
        /// </summary>
        public void Dispose()
        {
            if (_isDisposed)
                return;

            _flushTimer?.Dispose();
            FlushLogs(null);
            _writeSemaphore?.Dispose();

            _isDisposed = true;
        }

        #endregion
    }

    #region Supporting Classes

    /// <summary>
    /// Log entry data structure
    /// </summary>
    public sealed class LogEntry
    {
        public DateTime Timestamp { get; set; }
        public LogLevel Level { get; set; }
        public string Source { get; set; }
        public string Message { get; set; }
        public Exception Exception { get; set; }
        public int ThreadId { get; set; }

        public override string ToString()
        {
            return $"[{Timestamp:yyyy-MM-dd HH:mm:ss.fff}] [{Level}] [{Source}] [{ThreadId}] {Message}";
        }
    }

    /// <summary>
    /// Log entry event arguments
    /// </summary>
    public sealed class LogEntryEventArgs : EventArgs
    {
        public LogEntry LogEntry { get; }

        public LogEntryEventArgs(LogEntry logEntry)
        {
            LogEntry = logEntry;
        }
    }

    /// <summary>
    /// Log statistics data structure
    /// </summary>
    public sealed class LogStatistics
    {
        public int TotalLogs { get; set; }
        public int TraceCount { get; set; }
        public int DebugCount { get; set; }
        public int InformationCount { get; set; }
        public int WarningCount { get; set; }
        public int ErrorCount { get; set; }
        public int CriticalCount { get; set; }
        public DateTime? OldestLog { get; set; }
        public DateTime? NewestLog { get; set; }
        public Dictionary<string, int> SourceDistribution { get; set; } = new Dictionary<string, int>();
    }

    /// <summary>
    /// Log level enumeration
    /// </summary>
    public enum LogLevel
    {
        Trace = 0,
        Debug = 1,
        Information = 2,
        Warning = 3,
        Error = 4,
        Critical = 5
    }

    #endregion
}