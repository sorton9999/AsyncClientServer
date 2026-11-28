using CliServLib;
using TcpLib;

namespace TaskCommon.Messaging
{
    /// <summary>
    /// Contract for message validation at the protocol level.
    /// </summary>
    public interface IMessageValidator
    {
        /// <summary>
        /// Validates a message before processing.
        /// </summary>
        Result ValidateMessage(MessageData message);

        /// <summary>
        /// Validates a message type is registered.
        /// </summary>
        Result ValidateMessageType(MessageTypesEnum messageType);
    }
}