using System;

namespace TcpLib.Diagnostics
{
    /// <summary>
    /// Abstraction for logging in the messaging framework.
    /// </summary>
    public interface ILogger
    {
        void Log(LogLevel level, string message, Exception exception = null);
        void LogDebug(string message);
        void LogInformation(string message);
        void LogWarning(string message);
        void LogError(string message, Exception exception = null);
        void LogCritical(string message, Exception exception = null);
        void LogTrace(string message);

        bool IsEnabled(LogLevel level);
    }
}