using System;

namespace TcpLib.Exceptions
{
    /// <summary>
    /// Exception raised when message serialization or deserialization fails.
    /// </summary>
    public class MessageSerializationException : Exception
    {
        public Type SerializationType { get; set; }

        public MessageSerializationException(string message)
            : base(message)
        {
        }

        public MessageSerializationException(string message, Type serializationType)
            : base(message)
        {
            SerializationType = serializationType;
        }

        public MessageSerializationException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}