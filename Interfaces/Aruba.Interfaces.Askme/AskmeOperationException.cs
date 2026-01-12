using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Askme
{
    [Serializable]
    public class AskmeOperationException : Exception
    {
        private string _errorMessage;
        public AskmeOperationException()
            : base()
        { }
        public AskmeOperationException(string serializedRequest, IRestResponse response)
        {
            _errorMessage = string.Format("StatusCode: {0}; StatusDescription: {1}; ErrorMessage: {2}; Url: {6}; Request: {3}; ErrorException: {4}; Content: {5}",
                response.StatusCode, response.StatusDescription, response.ErrorMessage, serializedRequest.Replace("\"", "'"),
                FormatException(response.ErrorException), response.Content,
                (response.ResponseUri == null ? string.Empty : response.ResponseUri.OriginalString));
        }

        protected AskmeOperationException(SerializationInfo info, StreamingContext context)
           : base(info, context)
        {
            if (info != null)
                this._errorMessage = info.GetString("Message");
        }

        private string FormatException(Exception ex)
        {
            return ex == null ?
                null : ex.InnerException == null ? ex.Message : string.Format("Exception: {0}. InnerException: {1}", ex.Message, ex.InnerException.Message);
        }              

        public override string Message
        {
            get
            {
                return _errorMessage;
            }
        }                
    }
}
