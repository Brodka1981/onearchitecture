using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Entities;
using System;

namespace Aruba.WebApi.Notifications.Extensions
{
    public static class ApiResponseExtensions
    {
        public static void ThrowExceptionIfFailed(this ApiResponse response)
        {
            if (!response.Success)
            {
                var ex = new WorkflowOperationException(
                    new MessageCode
                    {
                        Code = response.ResultCode,
                        Message = response.ResultMessage,
                        MessageParameters = response.ResultMessageParameters
                    });

                if (!string.IsNullOrEmpty(response.ExceptionMessage))
                {
                    ex.SystemException = new Exception(response.ExceptionMessage);
                }

                throw ex;
            }
        }

        public static T ThrowExceptionIfFailed<T>(this ApiResponse<T> response)
        {
            ThrowExceptionIfFailed((ApiResponse)response);
            return response.Body;
        }
    }
}