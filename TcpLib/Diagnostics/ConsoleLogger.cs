using System;

namespace TcpLib.Diagnostics
{
    /// <summary>
    /// Simple console-based logger implementation.
    /// </summary>
    public class ConsoleLogger : ILogger
    {
        private readonly LogLevel _minimumLevel;
        private readonly string _categoryName;

        public ConsoleLogger(string categoryName, LogLevel minimumLevel = LogLevel.Information)
        {
            _categoryName = categoryName;
            _minimumLevel = minimumLevel;
        }

        public void Log(LogLevel level, string message, Exception exception = null)
        {
            if (!IsEnabled(level))
            {
                return;
            }

            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            var prefix = $"[{timestamp}] [{level,-11}] [{_categoryName}]";

            Console.WriteLine($"{prefix} {message}");

            if (exception != null)
            {
                Console.WriteLine($"{prefix} Exception: {exception.Message}");
                if (_minimumLevel <= LogLevel.Debug)
                {
                    Console.WriteLine($"{prefix} StackTrace: {exception.StackTrace}");
                }
            }
        }

        public void LogDebug(string message) => Log(LogLevel.Debug, message);
        public void LogInformation(string message) => Log(LogLevel.Information, message);
        public void LogWarning(string message) => Log(LogLevel.Warning, message);
        public void LogError(string message, Exception exception = null) => Log(LogLevel.Error, message, exception);
        public void LogCritical(string message, Exception exception = null) => Log(LogLevel.Critical, message, exception);
        public void LogTrace(string message) => Log(LogLevel.Trace, message);

        public bool IsEnabled(LogLevel level) => level >= _minimumLevel;
    }
}