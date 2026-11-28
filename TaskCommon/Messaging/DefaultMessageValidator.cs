using CliServLib;
using TcpLib;

namespace TaskCommon.Messaging
{
    /// <summary>
    /// Default implementation of message validation.
    /// </summary>
    public class DefaultMessageValidator : IMessageValidator
    {
        private readonly MessageRegistry _registry;

        public DefaultMessageValidator(MessageRegistry registry)
        {
            _registry = registry ?? throw new System.ArgumentNullException(nameof(registry));
        }

        public Result ValidateMessage(MessageData message)
        {
            if (message == null)
            {
                return Result.Fail("Message cannot be null");
            }

            if (message.id <= 0)
            {
                return Result.Fail("Message ID must be greater than 0");
            }

            if (string.IsNullOrWhiteSpace(message.name))
            {
                return Result.Fail("Message name cannot be empty");
            }

            return Result.Ok();
        }

        public Result ValidateMessageType(MessageTypesEnum messageType)
        {
            if (!_registry.IsMessageTypeRegistered(messageType))
            {
                return Result.Fail($"Message type {messageType} is not registered");
            }

            return Result.Ok();
        }
    }
}