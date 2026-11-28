using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CliServLib;
using CliServLib.Configuration;
using TcpLib.Diagnostics;
using TaskCommon.Messaging;

namespace TaskClient
{
    /// <summary>
    /// TaskClient Main Program - Refactored with Stage 1 Framework
    /// Demonstrates use of configuration builders, logging, metrics, and message validation.
    /// </summary>
    class Program
    {
        private static ClientConfiguration _config;
        private static ILogger _logger;
        private static PerformanceMetrics _metrics;
        private static bool _done = false;
        private static bool _reset = false;

        static void Main(string[] args)
        {
            try
            {
                // Initialize configuration from command-line arguments
                _config = ParseArgsAndBuildConfig(args);
                _logger = _config.Logger;
                _metrics = _config.Metrics;

                _logger.LogInformation("TaskClient Starting...");
                _logger.LogDebug($"Configuration: ServerIp={_config.ServerIp}, Port={_config.Port}, " +
                    $"ClientName={_config.ClientName}, LogLevel={_config.LogLevel}");

                // Run the client
                RunClient();

                // Shutdown
                _logger.LogInformation("TaskClient shutting down...");
                DisplayFinalMetrics();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"FATAL ERROR: {ex.Message}");
                _logger?.LogError("Fatal error in TaskClient", ex);
            }
            finally
            {
                _logger?.LogInformation("TaskClient stopped.");
                Console.WriteLine("Hit ENTER to Exit...");
                Console.ReadLine();
            }
        }

        public static ClientConfiguration GetConfiguration()
        {
            return _config;
        }

        /// <summary>
        /// Parses command-line arguments and builds client configuration.
        /// </summary>
        /// <remarks>
        /// Supported arguments:
        /// - "-ip IPADDRESS" - Server IP address
        /// - "-port N" - Server port
        /// - "-name CLIENTNAME" - Client name/identifier
        /// - "-loglevel [Trace|Debug|Information|Warning|Error|Critical]" - Set log level
        /// - "-metrics" - Enable performance metrics
        /// </remarks>
        private static ClientConfiguration ParseArgsAndBuildConfig(string[] args)
        {
            var builder = ClientConfigurationBuilder.Create();

            string serverIp = "127.0.0.1";
            int port = CliServDefaults.DfltPort;
            string clientName = "DefaultClient";
            bool enableMetrics = false;
            LogLevel logLevel = LogLevel.Information;

            for (int i = 0; i < args.Length; i++)
            {
                string arg = args[i];

                if (arg == "-ip" && i + 1 < args.Length)
                {
                    serverIp = args[i + 1];
                    i++;
                }
                else if (arg == "-port" && i + 1 < args.Length)
                {
                    if (int.TryParse(args[i + 1], out int portNum))
                    {
                        port = portNum;
                        i++;
                    }
                }
                else if (arg == "-name" && i + 1 < args.Length)
                {
                    clientName = args[i + 1];
                    i++;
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
                .WithServerIp(serverIp)
                .WithPort(port)
                .WithClientName(clientName)
                .WithLogLevel(logLevel)
                .WithLogger(new ConsoleLogger("TaskClient", logLevel))
                .WithMetricsEnabled(enableMetrics)
                .Build();

            return config;
        }

        /// <summary>
        /// Main client run loop - handles connection and message operations.
        /// </summary>
        private static void RunClient()
        {
            // Create the client example
            var clientExample = new TaskClientExample(_config.ServerIp, _config.Port);
            clientExample.SetLogger(_logger);
            clientExample.SetMetrics(_metrics);
            clientExample.ResetEvent += OnClientReset;

            _logger.LogInformation($"Connecting to server at {_config.ServerIp}:{_config.Port}");

            // Start the client
            clientExample.Start();

            // Wait for operation to complete
            _logger.LogDebug("Client started, waiting for completion...");
            WaitForClientCompletion(clientExample);

            _logger.LogInformation("Client operation completed");
        }

        /// <summary>
        /// Waits for the client to complete operations, monitoring reset events.
        /// </summary>
        private static void WaitForClientCompletion(TaskClientExample clientExample)
        {
            _done = false;
            _reset = false;
            int waitIterations = 0;
            const int maxWaitIterations = 3600; // 60 minutes with 1 second sleeps

            while (!_done && waitIterations < maxWaitIterations)
            {
                System.Threading.Thread.Sleep(1000);
                waitIterations++;

                if (!_reset)
                {
                    // Check if the client has a result
                    var runResult = clientExample.RunResult;
                    if (runResult != null)
                    {
                        _logger.LogInformation($"Client completed: Success={runResult.Success}");
                        if (runResult.Failure)
                        {
                            _logger.LogError($"Client error: {runResult.Error}");
                        }
                        _done = true;
                    }
                }
                else
                {
                    _logger.LogWarning("Reset detected, waiting for reconnection...");
                    _reset = false;
                }

                // Log periodic status updates
                if (waitIterations % 30 == 0) // Every 30 seconds
                {
                    _logger.LogDebug($"Client running... ({waitIterations} seconds elapsed)");
                }
            }

            if (waitIterations >= maxWaitIterations)
            {
                _logger.LogWarning("Client operation timeout");
            }
        }

        /// <summary>
        /// Handles client reset events.
        /// </summary>
        private static void OnClientReset(bool isResetting)
        {
            if (isResetting)
            {
                _logger.LogWarning("Client reset event received - attempting reconnection");
                _metrics?.RecordMetric("ClientReconnects", 1);
            }
            _reset = isResetting;
        }

        /// <summary>
        /// Displays final metrics before exit.
        /// </summary>
        private static void DisplayFinalMetrics()
        {
            if (_metrics != null)
            {
                Console.WriteLine("\n=== Final Performance Metrics ===");
                Console.WriteLine(_metrics.ToString());
                Console.WriteLine("==================================\n");
            }
        }
    }
}
