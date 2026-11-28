using System;

namespace TcpLib.Exceptions
{
    /// <summary>
    /// Exception raised when connection operations fail.
    /// </summary>
    public class ConnectionException : Exception
    {
        public ConnectionException(string message)
            : base(message)
        {
        }

        public ConnectionException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        public string ErrorDetails { get; set; }
    }
}