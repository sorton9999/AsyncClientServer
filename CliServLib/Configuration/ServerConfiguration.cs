using TcpLib.Diagnostics;

namespace CliServLib.Configuration
{
    /// <summary>
    /// Configuration settings for the message server.
    /// </summary>
    public class ServerConfiguration
    {
        public int Port { get; set; }
        public bool UseLocalhost { get; set; }
        public int BufferSize { get; set; }
        public int ReceiveTimeoutMs { get; set; }
        public int SendTimeoutMs { get; set; }
        public int ConnectTimeoutMs { get; set; }
        public int MaxConnections { get; set; }
        public LogLevel LogLevel { get; set; }
        public IMessageImplFactory MessageFactory { get; set; }
        public ILogger Logger { get; set; }
        public PerformanceMetrics Metrics { get; set; }

        public ServerConfiguration()
        {
            Port = CliServDefaults.DfltPort;
            UseLocalhost = false;
            BufferSize = CliServDefaults.BufferSize;
            ReceiveTimeoutMs = CliServDefaults.ReceiveTimeoutMs;
            SendTimeoutMs = CliServDefaults.SendTimeoutMs;
            ConnectTimeoutMs = CliServDefaults.ConnectTimeoutMs;
            MaxConnections = 100;
            LogLevel = LogLevel.Information;
            Logger = new ConsoleLogger("Server", LogLevel);
            Metrics = new PerformanceMetrics();
        }
    }
}