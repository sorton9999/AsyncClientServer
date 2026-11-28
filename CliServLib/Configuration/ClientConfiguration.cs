using TcpLib.Diagnostics;

namespace CliServLib.Configuration
{
    /// <summary>
    /// Configuration settings for the message client.
    /// </summary>
    public class ClientConfiguration
    {
        public string ServerIp { get; set; }
        public int Port { get; set; }
        public string ClientName { get; set; }
        public int BufferSize { get; set; }
        public int ReceiveTimeoutMs { get; set; }
        public int SendTimeoutMs { get; set; }
        public int ConnectTimeoutMs { get; set; }
        public LogLevel LogLevel { get; set; }
        public IMessageImplFactory MessageFactory { get; set; }
        public ILogger Logger { get; set; }
        public PerformanceMetrics Metrics { get; set; }

        public ClientConfiguration()
        {
            ServerIp = "127.0.0.1";
            Port = CliServDefaults.DfltPort;
            ClientName = "DefaultClient";
            BufferSize = CliServDefaults.BufferSize;
            ReceiveTimeoutMs = CliServDefaults.ReceiveTimeoutMs;
            SendTimeoutMs = CliServDefaults.SendTimeoutMs;
            ConnectTimeoutMs = CliServDefaults.ConnectTimeoutMs;
            LogLevel = LogLevel.Information;
            Logger = new ConsoleLogger("Client", LogLevel);
            Metrics = new PerformanceMetrics();
        }
    }
}