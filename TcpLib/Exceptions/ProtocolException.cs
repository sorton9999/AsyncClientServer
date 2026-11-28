using System;

namespace TcpLib.Exceptions
{
    /// <summary>
    /// Exception raised when protocol-level errors occur during message transmission/reception.
    /// </summary>
    public class ProtocolException : Exception
    {
        public int? ErrorCode { get; set; }

        public ProtocolException(string message)
            : base(message)
        {
        }

        public ProtocolException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        public ProtocolException(string message, int errorCode)
            : base(message)
        {
            ErrorCode = errorCode;
        }
    }
}