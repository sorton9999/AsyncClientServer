using System;
using CliServLib;
using TcpLib.Diagnostics;

namespace TaskCommon.Messaging
{
    /// <summary>
    /// Fluent builder for configuring the message registry. Simplifies message type registration.
    /// </summary>
    public class MessageRegistryBuilder
    {
        private readonly MessageRegistry _registry;

        private MessageRegistryBuilder(MessageRegistry registry = null)
        {
            _registry = registry ?? new MessageRegistry();
        }

        /// <summary>
        /// Creates a new builder with an optional custom logger.
        /// </summary>
        public static MessageRegistryBuilder Create(ILogger logger = null)
        {
            return new MessageRegistryBuilder(new MessageRegistry(logger));
        }

        /// <summary>
        /// Registers a message type with its implementation factory.
        /// </summary>
        public MessageRegistryBuilder Register<TImpl>(
            MessageTypesEnum messageType,
            string description = "")
            where TImpl : CliServLib.IMessageImpl, new()
        {
            _registry.RegisterMessageType(
                messageType,
                () => new TImpl(),
                description);

            return this;
        }

        /// <summary>
        /// Registers a message type with a custom factory function.
        /// </summary>
        public MessageRegistryBuilder RegisterCustom(
            MessageTypesEnum messageType,
            Func<CliServLib.IMessageImpl> implFactory,
            string description = "")
        {
            _registry.RegisterMessageType(messageType, implFactory, description);
            return this;
        }

        /// <summary>
        /// Registers all message types for the default implementation.
        /// </summary>
        public MessageRegistryBuilder RegisterDefaults()
        {
            // This is intentionally empty in base implementation
            // Derived implementations should override or call specific register methods
            return this;
        }

        /// <summary>
        /// Builds and returns the configured MessageRegistry.
        /// </summary>
        public MessageRegistry Build()
        {
            return _registry;
        }
    }
}