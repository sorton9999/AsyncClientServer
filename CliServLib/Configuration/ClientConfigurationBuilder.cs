using TcpLib.Diagnostics;

namespace CliServLib.Configuration
{
    /// <summary>
    /// Fluent builder for client configuration. Enables type-safe, chainable configuration.
    /// </summary>
    public class ClientConfigurationBuilder
    {
        private readonly ClientConfiguration _config = new ClientConfiguration();

        /// <summary>
        /// Creates a new ClientConfigurationBuilder instance.
        /// </summary>
        public static ClientConfigurationBuilder Create()
        {
            return new ClientConfigurationBuilder();
        }

        /// <summary>
        /// Sets the server IP address or hostname.
        /// </summary>
        public ClientConfigurationBuilder WithServerIp(string serverIp)
        {
            _config.ServerIp = serverIp;
            return this;
        }

        /// <summary>
        /// Sets the server port.
        /// </summary>
        public ClientConfigurationBuilder WithPort(int port)
        {
            _config.Port = port;
            return this;
        }

        /// <summary>
        /// Sets the client name/identifier.
        /// </summary>
        public ClientConfigurationBuilder WithClientName(string clientName)
        {
            _config.ClientName = clientName;
            return this;
        }

        /// <summary>
        /// Sets the buffer size for message transmission.
        /// </summary>
        public ClientConfigurationBuilder WithBufferSize(int bufferSize)
        {
            _config.BufferSize = bufferSize;
            return this;
        }

        /// <summary>
        /// Sets the receive timeout in milliseconds.
        /// </summary>
        public ClientConfigurationBuilder WithReceiveTimeout(int timeoutMs)
        {
            _config.ReceiveTimeoutMs = timeoutMs;
            return this;
        }

        /// <summary>
        /// Sets the send timeout in milliseconds.
        /// </summary>
        public ClientConfigurationBuilder WithSendTimeout(int timeoutMs)
        {
            _config.SendTimeoutMs = timeoutMs;
            return this;
        }

        /// <summary>
        /// Sets the connection timeout in milliseconds.
        /// </summary>
        public ClientConfigurationBuilder WithConnectTimeout(int timeoutMs)
        {
            _config.ConnectTimeoutMs = timeoutMs;
            return this;
        }

        /// <summary>
        /// Sets the logging level.
        /// </summary>
        public ClientConfigurationBuilder WithLogLevel(LogLevel logLevel)
        {
            _config.LogLevel = logLevel;
            return this;
        }

        /// <summary>
        /// Sets a custom logger implementation.
        /// </summary>
        public ClientConfigurationBuilder WithLogger(ILogger logger)
        {
            _config.Logger = logger;
            return this;
        }

        /// <summary>
        /// Sets the message factory for creating message implementations.
        /// </summary>
        public ClientConfigurationBuilder WithMessageFactory(IMessageImplFactory factory)
        {
            _config.MessageFactory = factory;
            return this;
        }

        /// <summary>
        /// Sets a custom performance metrics instance.
        /// </summary>
        public ClientConfigurationBuilder WithMetrics(PerformanceMetrics metrics)
        {
            _config.Metrics = metrics;
            return this;
        }

        /// <summary>
        /// Enables or disables performance metrics tracking.
        /// </summary>
        public ClientConfigurationBuilder WithMetricsEnabled(bool enabled)
        {
            if (!enabled)
            {
                _config.Metrics = null;
            }
            else if (_config.Metrics == null)
            {
                _config.Metrics = new PerformanceMetrics();
            }
            return this;
        }

        /// <summary>
        /// Builds and returns the configured ClientConfiguration instance.
        /// </summary>
        public ClientConfiguration Build()
        {
            return _config;
        }
    }
}