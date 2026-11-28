using TcpLib.Diagnostics;

namespace CliServLib.Configuration
{
    /// <summary>
    /// Fluent builder for server configuration. Enables type-safe, chainable configuration.
    /// </summary>
    public class ServerConfigurationBuilder
    {
        private readonly ServerConfiguration _config = new ServerConfiguration();

        /// <summary>
        /// Creates a new ServerConfigurationBuilder instance.
        /// </summary>
        public static ServerConfigurationBuilder Create()
        {
            return new ServerConfigurationBuilder();
        }

        /// <summary>
        /// Sets the server port.
        /// </summary>
        public ServerConfigurationBuilder WithPort(int port)
        {
            _config.Port = port;
            return this;
        }

        /// <summary>
        /// Sets whether the server uses localhost only.
        /// </summary>
        public ServerConfigurationBuilder WithLocalhost(bool useLocalhost = true)
        {
            _config.UseLocalhost = useLocalhost;
            return this;
        }

        /// <summary>
        /// Sets the buffer size for message transmission.
        /// </summary>
        public ServerConfigurationBuilder WithBufferSize(int bufferSize)
        {
            _config.BufferSize = bufferSize;
            return this;
        }

        /// <summary>
        /// Sets the receive timeout in milliseconds.
        /// </summary>
        public ServerConfigurationBuilder WithReceiveTimeout(int timeoutMs)
        {
            _config.ReceiveTimeoutMs = timeoutMs;
            return this;
        }

        /// <summary>
        /// Sets the send timeout in milliseconds.
        /// </summary>
        public ServerConfigurationBuilder WithSendTimeout(int timeoutMs)
        {
            _config.SendTimeoutMs = timeoutMs;
            return this;
        }

        /// <summary>
        /// Sets the connection timeout in milliseconds.
        /// </summary>
        public ServerConfigurationBuilder WithConnectTimeout(int timeoutMs)
        {
            _config.ConnectTimeoutMs = timeoutMs;
            return this;
        }

        /// <summary>
        /// Sets the maximum number of concurrent connections.
        /// </summary>
        public ServerConfigurationBuilder WithMaxConnections(int maxConnections)
        {
            _config.MaxConnections = maxConnections;
            return this;
        }

        /// <summary>
        /// Sets the logging level.
        /// </summary>
        public ServerConfigurationBuilder WithLogLevel(LogLevel logLevel)
        {
            _config.LogLevel = logLevel;
            return this;
        }

        /// <summary>
        /// Sets a custom logger implementation.
        /// </summary>
        public ServerConfigurationBuilder WithLogger(ILogger logger)
        {
            _config.Logger = logger;
            return this;
        }

        /// <summary>
        /// Sets the message factory for creating message implementations.
        /// </summary>
        public ServerConfigurationBuilder WithMessageFactory(IMessageImplFactory factory)
        {
            _config.MessageFactory = factory;
            return this;
        }

        /// <summary>
        /// Sets a custom performance metrics instance.
        /// </summary>
        public ServerConfigurationBuilder WithMetrics(PerformanceMetrics metrics)
        {
            _config.Metrics = metrics;
            return this;
        }

        /// <summary>
        /// Enables or disables performance metrics tracking.
        /// </summary>
        public ServerConfigurationBuilder WithMetricsEnabled(bool enabled)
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
        /// Builds and returns the configured ServerConfiguration instance.
        /// </summary>
        public ServerConfiguration Build()
        {
            return _config;
        }
    }
}