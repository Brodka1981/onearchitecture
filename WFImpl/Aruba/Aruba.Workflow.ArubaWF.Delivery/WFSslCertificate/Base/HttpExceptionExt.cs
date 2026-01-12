using System;
using System.Net;

namespace HttClientBase
{
    [Serializable]
    public class HttpExceptionExt : Exception
    {
        public string ResponseJson { get; set; }
        public string ResponseBody { get; set; }
        public HttpStatusCode StatusCode { get; }
        public string HttpStatusCode { get; set; }

        public HttpExceptionExt()
        { }

        public HttpExceptionExt(string message, string responseJson, string responseBody, HttpStatusCode statusCode)
            : base(message)
        {
            ResponseBody = responseBody;
            ResponseJson = responseJson;
            StatusCode = statusCode;
        }

        public HttpExceptionExt(string message, Exception innerException)
            : base(message, innerException)
        { }

        public HttpExceptionExt(string message) : base(message)
        { }

        protected HttpExceptionExt(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext)
        { }
    }
}