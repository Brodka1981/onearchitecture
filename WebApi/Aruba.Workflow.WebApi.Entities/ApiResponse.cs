using Aruba.Config.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Configuration;

namespace Aruba.Workflow.WebApi.Entities
{
    public class ApiResponse
    {
        public bool IsAsync { get; set; }
        public int? MessageId { get; set; }
        public bool Success { get; set; }
        public string ResultCode { get; set; }
        public string ResultMessage { get; set; }
        public List<string> ResultMessageParameters { get; set; }
        private string _exceptionMessage;

        private static bool _includeExceptionDetailInOutput = ConfigurationManager.AppSettings.Get("IncludeExceptionDetailInOutput").ToBool();
        public string ExceptionMessage
        {
            get
            {   
                if (_includeExceptionDetailInOutput)
                    return _exceptionMessage;
                else
                    return null;
            }
            set
            {
                _exceptionMessage = value;
            }
        }
        public ValidationResultSummary ValidationResultSummary { get; set; }
        public string Version { get; set; }

        public ApiResponse()
        { }

        public ApiResponse(MessageCode messageCode)
        {
            if (messageCode.MessageType == MessageCode.enMessageType.Error || messageCode.MessageType == MessageCode.enMessageType.Warning)
                Success = false;
            else
                Success = true;

            SetMessageCode(messageCode);
        }

        public void SetMessageCode(MessageCode messageCode)
        {
            ResultCode = messageCode.Code;
            ResultMessage = messageCode.Message;
            ResultMessageParameters = messageCode.MessageParameters;
        }

        public string GetValidationResultSummaryInfoDetails()
        {
            if (ValidationResultSummary != null)
                return ValidationResultSummary.GetInfoDetails();
            return "";
        }

    }

    public class ApiResponse<T> : ApiResponse
    {
        public T Body { get; set; }

        public ApiResponse()
            : base()
        { }

        public ApiResponse(MessageCode messageCode)
            : base(messageCode)
        {
        }

        public ApiResponse(ApiResponse apiResponse)
        {
            IsAsync = apiResponse.IsAsync;
            MessageId = apiResponse.MessageId;
            Success = apiResponse.Success;
            ResultCode = apiResponse.ResultCode;
            ResultMessage = apiResponse.ResultMessage;
            ResultMessageParameters = apiResponse.ResultMessageParameters;
            ExceptionMessage = apiResponse.ExceptionMessage;
            ValidationResultSummary = apiResponse.ValidationResultSummary;
            Version = apiResponse.Version;
        }
    }
}