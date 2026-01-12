using Aruba.Interfaces.DeliveryProvider.Entities;
using Aruba.ServiceReferences.SmsService;
using System;

namespace Aruba.Interfaces.DeliveryProvider.SmsProvider
{
    public sealed class SMSError : DeliveryProviderError
    {
        public string Message { get; set; }

        public SMSError(WebServiceResultOfSmsSendResult result)
        {
            Message = result.ResultMessage;
            var exceptionInfo = result.ExceptionInfo;
            if (exceptionInfo != null)
            {
                RawErrorText =
                    string.Join(
                        Environment.NewLine, 
                        new[] { exceptionInfo.Source, exceptionInfo.Message, exceptionInfo.StackTrace });
            }
        }
    }
}
