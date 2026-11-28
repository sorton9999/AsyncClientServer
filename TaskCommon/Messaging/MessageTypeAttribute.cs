using System;

namespace TaskCommon.Messaging
{
    /// <summary>
    /// Attribute to mark message types for automatic registry discovery.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class)]
    public class MessageTypeAttribute : Attribute
    {
        public MessageTypesEnum MessageType { get; set; }
        public string Description { get; set; }

        public MessageTypeAttribute(MessageTypesEnum messageType, string description = "")
        {
            MessageType = messageType;
            Description = description;
        }
    }
}