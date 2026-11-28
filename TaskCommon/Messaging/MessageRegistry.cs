using System;
using System.Collections.Generic;
using System.Linq;
using CliServLib;
using TcpLib;
using TcpLib.Diagnostics;

namespace TaskCommon.Messaging
{
    /// <summary>
    /// Central registry for message types and their associated implementations.
    /// Follows the Registry pattern for decoupled message handling.
    /// </summary>
    public class MessageRegistry
    {
        private readonly Dictionary<MessageTypesEnum, MessageTypeDescriptor> _registry = 
            new Dictionary<MessageTypesEnum, MessageTypeDescriptor>();

        private readonly object _lockObj = new object();
        private readonly ILogger _logger;

        public MessageRegistry(ILogger logger = null)
        {
            _logger = logger ?? NullLogger.Instance;
        }

        /// <summary>
        /// Registers a message type with its implementation factory and validator.
        /// </summary>
        public Result RegisterMessageType(
            MessageTypesEnum messageType,
            Func<CliServLib.IMessageImpl> implFactory,
            string description = "")
        {
            if (implFactory == null)
            {
                return Result.Fail($"Message type {messageType}: implFactory cannot be null");
            }

            lock (_lockObj)
            {
                if (_registry.ContainsKey(messageType))
                {
                    var msg = $"Message type {messageType} is already registered";
                    _logger.LogWarning(msg);
                    return Result.Fail(msg);
                }

                var descriptor = new MessageTypeDescriptor
                {
                    MessageType = messageType,
                    ImplFactory = implFactory,
                    Description = description,
                    RegisteredAt = DateTime.Now
                };

                _registry[messageType] = descriptor;
                _logger.LogDebug($"Registered message type: {messageType} - {description}");

                return Result.Ok();
            }
        }

        /// <summary>
        /// Gets a message implementation for the specified type.
        /// </summary>
        public Result<CliServLib.IMessageImpl> GetMessageImpl(MessageTypesEnum messageType)
        {
            lock (_lockObj)
            {
                if (!_registry.ContainsKey(messageType))
                {
                    return Result.Fail<CliServLib.IMessageImpl>($"Message type {messageType} is not registered");
                }

                try
                {
                    var impl = _registry[messageType].ImplFactory();
                    return Result.Ok(impl);
                }
                catch (Exception ex)
                {
                    var msg = $"Error creating implementation for message type {messageType}";
                    _logger.LogError(msg, ex);
                    return Result.Fail<CliServLib.IMessageImpl>(msg + ": " + ex.Message);
                }
            }
        }

        /// <summary>
        /// Determines if a message type is registered.
        /// </summary>
        public bool IsMessageTypeRegistered(MessageTypesEnum messageType)
        {
            lock (_lockObj)
            {
                return _registry.ContainsKey(messageType);
            }
        }

        /// <summary>
        /// Gets all registered message types.
        /// </summary>
        public IEnumerable<MessageTypeDescriptor> GetAllRegisteredTypes()
        {
            lock (_lockObj)
            {
                return _registry.Values.ToList();
            }
        }

        /// <summary>
        /// Gets the descriptor for a specific message type.
        /// </summary>
        public MessageTypeDescriptor GetDescriptor(MessageTypesEnum messageType)
        {
            lock (_lockObj)
            {
                return _registry.ContainsKey(messageType) ? _registry[messageType] : null;
            }
        }

        /// <summary>
        /// Unregisters a message type (useful for testing or dynamic registration).
        /// </summary>
        public Result UnregisterMessageType(MessageTypesEnum messageType)
        {
            lock (_lockObj)
            {
                if (!_registry.ContainsKey(messageType))
                {
                    return Result.Fail($"Message type {messageType} is not registered");
                }

                _registry.Remove(messageType);
                _logger.LogDebug($"Unregistered message type: {messageType}");

                return Result.Ok();
            }
        }

        /// <summary>
        /// Clears all registered message types.
        /// </summary>
        public void Clear()
        {
            lock (_lockObj)
            {
                _registry.Clear();
                _logger.LogDebug("Message registry cleared");
            }
        }

        /// <summary>
        /// Descriptor for a registered message type.
        /// </summary>
        public class MessageTypeDescriptor
        {
            public MessageTypesEnum MessageType { get; set; }
            public Func<CliServLib.IMessageImpl> ImplFactory { get; set; }
            public string Description { get; set; }
            public DateTime RegisteredAt { get; set; }

            public override string ToString()
            {
                return $"{MessageType} - {Description} (Registered: {RegisteredAt:G})";
            }
        }
    }
}