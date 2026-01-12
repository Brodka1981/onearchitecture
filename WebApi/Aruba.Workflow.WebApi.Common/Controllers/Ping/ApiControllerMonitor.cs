using Aruba.Business.ReadModel.Monitor;
using Aruba.MessageBrokerSystem.DAL;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Aruba.Workflow.WebApi.Common.Controllers
{
    public class MonitorController : ApiControllerBase
    {
        public ApiResponse<bool> Ping([FromBody]string queueConfigName)
        {
            var apiRequest = Helper.GetApiRequest<string>(queueConfigName);

            if (!string.IsNullOrEmpty(queueConfigName))
                queueConfigName = queueConfigName.Trim();

            if (string.IsNullOrEmpty(queueConfigName))
            {
                return new ApiResponse<bool>(MessageCodesSystem.VLD_SYS_WEBAPI_VALIDATION_FAILED)
                {
                    ExceptionMessage = "Queue parameter not found"
                };
            }
            else if (queueConfigName == ".")
            {
                return new ApiResponse<bool>() { Success = true, Body = true };
            }

            MessageBrokerRequest messageBrokerRequest = Helper.CreateMessageBrokerRequest(apiRequest);
            messageBrokerRequest.WorkflowClassAssembly = "Aruba.Workflow.ArubaWF";
            messageBrokerRequest.WorkflowClassName = "Aruba.Workflow.ArubaWF.WFMonitor.WFPing";
            messageBrokerRequest.QueueConfigName = queueConfigName;
            var response = Helper.CallWorkflow(messageBrokerRequest);
            return ApiControllerHelper.GetApiresponseFromMessageBrokerResponse<bool>(response);
        }

        public ApiResponse<bool> PingVolatile([FromBody]string queueConfigName)
        {
            var apiRequest = Helper.GetApiRequest<string>(queueConfigName);

            if (!string.IsNullOrEmpty(queueConfigName))
                queueConfigName = queueConfigName.Trim();

            if (string.IsNullOrEmpty(queueConfigName))
            {
                return new ApiResponse<bool>(MessageCodesSystem.VLD_SYS_WEBAPI_VALIDATION_FAILED)
                {
                    ExceptionMessage = "Queue parameter not found"
                };
            }
            else if (queueConfigName == ".")
            {
                return new ApiResponse<bool>() { Success = true, Body = true };
            }

            MessageBrokerRequest messageBrokerRequest = Helper.CreateMessageBrokerRequest(apiRequest);
            messageBrokerRequest.WorkflowClassAssembly = "Aruba.Workflow.ArubaWF";
            messageBrokerRequest.WorkflowClassName = "Aruba.Workflow.ArubaWF.WFMonitor.WFPing";
            messageBrokerRequest.QueueConfigName = queueConfigName;
            messageBrokerRequest.IsVolatile = true;
            var response = Helper.CallWorkflow(messageBrokerRequest);
            return ApiControllerHelper.GetApiresponseFromMessageBrokerResponse<bool>(response);
        }

        public ApiResponse<WebApiCallState> GetWebApiCallState(int? response_MessageId, string request_SessionID, string request_Controller, string request_Action)
        {
            var apiResponse = new ApiResponse<WebApiCallState>();
            apiResponse.Success = true;
            apiResponse.Body = new WebApiCallState();
            apiResponse.Body.ResultMessageId = response_MessageId;

            var logWebApis = ArubaMessageBrokerDal.GetLogWebApi(response_MessageId, request_SessionID, request_Controller, request_Action);

            foreach (var logWebApi in logWebApis)
            {
                apiResponse.Body.IsWebApiProcessed = true;

                if (logWebApi.LogType.Equals("REQUEST"))
                {
                    apiResponse.Body.HasWebApiRequest = true;
                    apiResponse.Body.RequestWebApiDate = logWebApi.Request_Date;
                }

                if (logWebApi.LogType.Equals("RESPONSE"))
                {   
                    apiResponse.Body.HasWebApiRequest = true;
                    apiResponse.Body.HasWebApiResponse = true;
                    apiResponse.Body.RequestWebApiDate = logWebApi.Request_Date;
                    apiResponse.Body.ResponseWebApiDate = logWebApi.Response_Date;

                    apiResponse.Body.ResultMessageId = logWebApi.Response_MessageId;

                    apiResponse.Body.IsWebApiSuccess = logWebApi.Response_Success.GetValueOrDefault();
                    apiResponse.Body.WebApiResultCode = logWebApi.Response_ResultCode;
                    apiResponse.Body.WebApiResultMessage = logWebApi.Response_ResultMessage;
                    apiResponse.Body.WebApiExceptionMessage = logWebApi.Response_ExceptionMessage;
                    apiResponse.Body.WebApiValidationResultSummary = logWebApi.Response_ValidationResultSummary;

                    break;
                }
            }

            if (apiResponse.Body.ResultMessageId.HasValue)
            {
                var messageQueue = ArubaMessageBrokerDal.GetMessageQueue(apiResponse.Body.ResultMessageId.Value);

                if (messageQueue != null)
                {
                    apiResponse.Body.IsMessageQueueEnqueued = true;
                    apiResponse.Body.IsMessageQueueProcessed = messageQueue.IsProcessed;
                    apiResponse.Body.IsMessageQueueSuccess = messageQueue.IsSuccess.GetValueOrDefault();
                    apiResponse.Body.MessageQueueError = messageQueue.Error;

                    apiResponse.Body.MessageQueueLogStack = GetMessageQueueLogStack(messageQueue);

                }
                else
                {
                    apiResponse.Body.IsMessageQueueEnqueued = false;
                }
            }

            return apiResponse;
        }

        private MessageQueueLogStack GetMessageQueueLogStack(MessageQueue messageQueue, int internalRecusiveCheck = 1)
        {
            var messageQueueLogStack = new MessageQueueLogStack();
            messageQueueLogStack.MessageId = messageQueue.MessageID;
            messageQueueLogStack.WorkFlow = messageQueue.WorkflowClassName;
            messageQueueLogStack.IsProcessed = messageQueue.IsProcessed;
            messageQueueLogStack.IsSuccess = messageQueue.IsSuccess.GetValueOrDefault();
            messageQueueLogStack.Error = messageQueue.Error;
            messageQueueLogStack.Children = new List<MessageQueueLogStack>();

            if (internalRecusiveCheck > 10)
                return messageQueueLogStack;

            var messageQueuesChildren = ArubaMessageBrokerDal.GetParentMessageQueuesLog(messageQueue.MessageID);
            if (messageQueuesChildren != null && messageQueuesChildren.Count > 0)
            {   
                foreach (var messageQueuesChild in messageQueuesChildren)
                {
                    messageQueueLogStack.Children.Add(GetMessageQueueLogStack(messageQueuesChild, internalRecusiveCheck + 1));
                }
            }

            return messageQueueLogStack;
        }
    }
}
