using System;

namespace TcpLib.Diagnostics
{
    /// <summary>
    /// No-op logger implementation. Useful for tests or when logging is disabled.
    /// </summary>
    public class NullLogger : ILogger
    {
        public static readonly ILogger Instance = new NullLogger();

        public void Log(LogLevel level, string message, Exception exception = null) { }
        public void LogDebug(string message) { }
        public void LogInformation(string message) { }
        public void LogWarning(string message) { }
        public void LogError(string message, Exception exception = null) { }
        public void LogCritical(string message, Exception exception = null) { }
        public void LogTrace(string message) { }
        public bool IsEnabled(LogLevel level) => false;
    }
}