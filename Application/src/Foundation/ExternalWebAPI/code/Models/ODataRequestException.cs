using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;

namespace BG.Foundation.ExternalWebAPI.Models
{
    [ExcludeFromCodeCoverage]
    [Serializable]
    public class ODataRequestException : System.Exception
    {
        public int ErrorCode { get; private set; }
        public int StatusCode { get; private set; }
        public string ReasonPhrase { get; private set; }

        public ODataRequestException(string message)
            : base(message)
        {
        }

        public ODataRequestException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        // Without this constructor, deserialization will fail
        protected ODataRequestException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }

        public ODataRequestException(int errorCode, int statusCode, string reasonPhrase, string message) : base(message)
        {
            ErrorCode = errorCode;
            StatusCode = statusCode;
            ReasonPhrase = reasonPhrase;
        }
    }
}