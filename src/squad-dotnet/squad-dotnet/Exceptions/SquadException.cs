using System;

namespace squad_dotnet.Exceptions
{
    public class SquadException : Exception
    {
        public SquadException(string message) : base(message)
        {
        }

        public SquadException(string message, string errorCode, int httpStatusCode) : base(message)
        {
            ErrorCode = errorCode;
            HttpStatusCode = httpStatusCode;
        }

        public SquadException(string message, Exception innerException) : base(message, innerException)
        {
        }

        public string ErrorCode { get; }
        public int HttpStatusCode { get; }
    }
}