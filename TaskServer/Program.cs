using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CliServLib;
using CliServLib.Configuration;
using TcpLib.Diagnostics;
using TaskCommon.Messaging;
using System.ComponentModel;

namespace TaskServer
{
    /// <summary>
    /// TaskServer Main Program - Refactored with Stage 1 Framework
    /// Demonstrates use of configuration builders, logging, metrics, and message registry.
    /// </summary>
    class Program
    {
        private static ServerConfiguration _config;
        private static MessageRegistry _messageRegistry;
        private static ILogger _logger;

        static void Main(string[] args)
        {
            try
            {
                // Initialize configuration from command-line arguments
                _config = ParseArgsAndBuildConfig(args);
                _logger = _config.Logger;

                _logger.LogInformation("TaskServer Starting...");
                _logger.LogDebug($"Configuration: Port={_config.Port}, UseLocalhost={_config.UseLocalhost}, " +
                    $"LogLevel={_config.LogLevel}, MaxConnections={_config.MaxConnections}");

                // Initialize message registry with all supported message types
                _messageRegistry = InitializeMessageRegistry();
                
                _logger.LogInformation($"Message Registry initialized with {_messageRegistry.GetAllRegisteredTypes().Count()} message types");

                // Create and start the message server
                var server = CreateAndStartServer(_config, _messageRegistry);
                if (server == null)
                {
                    _logger.LogCritical("Failed to create message server");
                    return;
                }

                // Run the server main loop
                RunServerLoop(server);

                // Shutdown
                _logger.LogInformation("TaskServer shutting down...");
                _logger.LogInformation(_config.Metrics?.ToString() ?? "Metrics not enabled");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"FATAL ERROR: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
            }
            finally
            {
                _logger?.LogInformation("TaskServer stopped.");
                Console.WriteLine("Hit ENTER to Exit...");
                Console.ReadLine();
            }
            ThreadedReceiver.ServerDataReceived += ThreadedReceiver_ServerDataReceived;
        }

        private static void ThreadedReceiver_ServerDataReceived(object sender, AsyncCompletedEventArgs e)
        {
            if (e.Error == null)
            {
                ReceiveData data = e.UserState as ReceiveData;
                if (data != null)
                {
                    Log($"Data received from client {data.clientHandle}: {data.clientData}", LogLevel.Debug);
                    GetConfiguration().Metrics?.RecordMetric("DataReceived", data.clientData.length);
                }
            }
            else
            {
                Log($"Error receiving data: {e.Error.Message}", LogLevel.Error);
            }
        }

        public static ServerConfiguration GetConfiguration()
        {
            return _config;
        }

        public static void Log(string message, LogLevel level = LogLevel.Information)
        {
            _logger?.Log(level, message);
        }

        /// <summary>
        /// Parses command-line arguments and builds server configuration.
        /// </summary>
        /// <remarks>
        /// Supported arguments:
        /// - "localhost" or "127.0.0.1" - Use localhost only
        /// - "-port N" - Set port to N
        /// - "-loglevel [Trace|Debug|Information|Warning|Error|Critical]" - Set log level
        /// - "-metrics" - Enable performance metrics
        /// </remarks>
        private static ServerConfiguration ParseArgsAndBuildConfig(string[] args)
        {
            var builder = ServerConfigurationBuilder.Create();
            
            bool enableMetrics = false;
            LogLevel logLevel = LogLevel.Information;
            bool useLocalhost = false;
            int port = CliServDefaults.DfltPort;

            for (int i = 0; i < args.Length; i++)
            {
                string arg = args[i];
                
                if (arg == "localhost" || arg == "127.0.0.1")
                {
                    useLocalhost = true;
                }
                else if (arg == "-port" && i + 1 < args.Length)
                {
                    if (int.TryParse(args[i + 1], out int portNum))
                    {
                        port = portNum;
                        i++;
                    }
                }
                else if (arg == "-loglevel" && i + 1 < args.Length)
                {
                    if (Enum.TryParse(args[i + 1], out LogLevel level))
                    {
                        logLevel = level;
                        i++;
                    }
                }
                else if (arg == "-metrics")
                {
                    enableMetrics = true;
                }
            }

            var config = builder
                .WithPort(port)
                .WithLocalhost(useLocalhost)
                .WithLogLevel(logLevel)
                .WithLogger(new ConsoleLogger("TaskServer", logLevel))
                .WithMetricsEnabled(enableMetrics)
                .Build();

            return config;
        }

        /// <summary>
        /// Initializes the message registry with all supported message types.
        /// This ensures type safety and centralized message handling configuration.
        /// </summary>
        private static MessageRegistry InitializeMessageRegistry()
        {
            try
            {
                var logger = _config.Logger;
                var registry = MessageRegistryBuilder.Create(logger)
                    .Register<GlobalMessageImpl>(
                        TaskCommon.MessageTypesEnum.GLOBAL_MSG_TYPE,
                        "Broadcast message to all connected clients")
                    .Register<UserMessageImpl>(
                        TaskCommon.MessageTypesEnum.USER_MSG_TYPE,
                        "Direct message to specific user")
                    .Register<AllUsersMessageImpl>(
                        TaskCommon.MessageTypesEnum.ALL_USERS_MSG_TYPE,
                        "Send message to all users")
                    .Register<GetUserNameMessageImpl>(
                        TaskCommon.MessageTypesEnum.GET_USERS_MSG_TYPE,
                        "Request list of all connected users")
                    .Register<ExitMessageImpl>(
                        TaskCommon.MessageTypesEnum.CLIENT_EXIT_MSG_TYPE,
                        "Client exit/disconnect message")
                    .Register<FileMessageImpl>(
                        TaskCommon.MessageTypesEnum.FILE_MSG_TYPE,
                        "File transfer message")
                    .Build();

                return registry;
            }
            catch (Exception ex)
            {
                _logger.LogError("Failed to initialize message registry", ex);
                throw;
            }
        }

        /// <summary>
        /// Creates and starts the message server with the provided configuration.
        /// </summary>
        private static MessageServer CreateAndStartServer(ServerConfiguration config, MessageRegistry registry)
        {
            try
            {
                var server = new MessageServer(config.UseLocalhost, config.Port);
                
                // Set the message factory
                // Note: Creating an adapter factory that uses the registry
                server.MessageFactory = new RegistryAdaptedMessageFactory(registry, _logger);
                
                _logger.LogInformation($"MessageServer created on port {config.Port}");
                _logger.LogDebug($"Server listening with UseLocalhost={config.UseLocalhost}");
                
                return server;
            }
            catch (Exception ex)
            {
                _logger.LogError("Failed to create message server", ex);
                throw;
            }
        }

        /// <summary>
        /// Runs the main server loop, handling user input and monitoring client status.
        /// </summary>
        private static void RunServerLoop(MessageServer server)
        {
            _logger.LogInformation("Server ready. Enter 'status', 'metrics', or 'exit'.");

            bool isDone = false;

            while (!isDone && !server.AllClientsRemoved)
            {
                Console.Write("Server> ");
                string entry = Console.ReadLine();

                if (entry == null)
                {
                    _logger.LogWarning("Console input closed. Shutting down the server.");
                    break;
                }

                switch (entry.Trim().ToLowerInvariant())
                {
                    case "status":
                        DisplayServerStatus(server);
                        break;

                    case "metrics":
                        Console.WriteLine(_config.Metrics?.ToString() ?? "Metrics not enabled");
                        break;

                    case "exit":
                        _logger.LogWarning("Server exit command received");
                        _config.Metrics?.RecordMetric("ServerShutdown", 1);
                        isDone = true;
                        break;

                    case "":
                        break;

                    default:
                        Console.WriteLine("Unknown command. Enter 'status', 'metrics', or 'exit'.");
                        break;
                }
            }

            try
            {
                _logger.LogInformation("Shutting down all client connections...");
                server.RemoveAllClients();
                server.ServerIsDone = true;
                _logger.LogInformation("Server shutdown complete");
            }
            catch (Exception ex)
            {
                _logger.LogError("Error during server shutdown", ex);
            }
            finally
            {
                _logger?.LogInformation("TaskServer stopped.");
            }
        }

        /// <summary>
        /// Displays current server status.
        /// </summary>
        private static void DisplayServerStatus(MessageServer server)
        {
            Console.WriteLine("\n=== Server Status ===");
            Console.WriteLine($"Clients All Done: {server.ClientsAllDone()}");
            Console.WriteLine($"All Clients Removed: {server.AllClientsRemoved}");
            Console.WriteLine($"Connected Clients: {server.ClientHandleToUserName.Count}");
            
            if (server.ClientHandleToUserName.Count > 0)
            {
                Console.WriteLine("Connected Users:");
                foreach (var kvp in server.ClientHandleToUserName)
                {
                    Console.WriteLine($"  - {kvp.Value} (Handle: {kvp.Key})");
                }
            }
            
            Console.WriteLine("====================\n");
        }
    }

    /// <summary>
    /// Adapter factory that wraps the MessageRegistry to be compatible with IMessageImplFactory.
    /// This allows the registry to be used seamlessly with existing MessageServer code.
    /// </summary>
    public class RegistryAdaptedMessageFactory : CliServLib.IMessageImplFactory
    {
        private readonly MessageRegistry _registry;
        private readonly ILogger _logger;

        public RegistryAdaptedMessageFactory(MessageRegistry registry, ILogger logger)
        {
            _registry = registry ?? throw new ArgumentNullException(nameof(registry));
            _logger = logger ?? NullLogger.Instance;
        }

        public CliServLib.IMessageImpl MakeMessageImpl(int msgType, long clientHandle)
        {
            try
            {
                // Try to parse the int as the enum
                if (Enum.TryParse(msgType.ToString(), out TaskCommon.MessageTypesEnum msgTypeEnum))
                {
                    var result = _registry.GetMessageImpl(msgTypeEnum);
                    
                    if (result.Failure)
                    {
                        _logger.LogWarning($"Message type {msgTypeEnum} not registered for client {clientHandle}");
                        return null;
                    }
                    
                    _logger.LogTrace($"Created message impl for type {msgTypeEnum}, client {clientHandle}");
                    return result.Value;
                }
                
                _logger.LogWarning($"Unknown message type: {msgType}");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating TaskCommon.IMessageImpl for type {msgType}", ex);
                return null;
            }
        }

        public CliServLib.IMessageImpl GetMessageImpl(int msgType)
        {
            try
            {
                if (Enum.TryParse(msgType.ToString(), out TaskCommon.MessageTypesEnum msgTypeEnum))
                {
                    var result = _registry.GetMessageImpl(msgTypeEnum);
                    return result.Success ? result.Value : null;
                }
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting message impl for type {msgType}", ex);
                return null;
            }
        }
    }
}
