using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Entities;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using System.Web.Http.Controllers;

namespace Aruba.Workflow.WebApi.Common.Controllers.Base
{
    public class ApiControllerHelper
    {
        public ApiControllerBase Controller { get; private set; }

        public ApiControllerHelper(ApiControllerBase controller)
        {
            Controller = controller;
        }

        // Instance
        public MessageBrokerRequest CreateMessageBrokerRequest<T>(ApiRequest<T> apiRequest)
        {
            return CreateMessageBrokerRequest(Controller, apiRequest);
        }

        public MessageBrokerResponse CallWorkflow(MessageBrokerRequest messageBrokerRequest)
        {
            return CallWorkflow(Controller, messageBrokerRequest);
        }

        public ApiResponse<Tout> CallWorkflow<Tin, Tout>(ApiRequest<Tin> apiRequest)
        {
            return CallWorkflow<Tin, Tout>(Controller, apiRequest);
        }

        public ApiResponse<Tout> CallWorkflow<Tin, Tout>(ApiRequest apiRequest, Tin body)
        {
            return CallWorkflow<Tin, Tout>(Controller, apiRequest, body);
        }

        public void MockProducer(IProviderProducer producer)
        {
            MockProducer(Controller, producer);
        }

        public void MockHttp(HttpControllerContext httpControllerContext, HttpRequestMessage httpRequestMessage)
        {
            MockHttp(Controller, httpControllerContext, httpRequestMessage);
        }

        public string GetControllerName()
        {
            return GetControllerName(Controller);
        }

        public string GetActionName()
        {
            return GetActionName(Controller);
        }
        
        public ApiRequest GetApiRequest()
        {
            return GetApiRequest(Controller);
        }

        public ApiRequest<T> GetApiRequest<T>(T body)
        {
            return GetApiRequest<T>(Controller, body);
        }

        // Static
        public static MessageBrokerRequest CreateMessageBrokerRequest<T>(ApiControllerBase controller, ApiRequest<T> apiRequest)
        {
            var messageBrokerRequest = new MessageBrokerRequest();

            messageBrokerRequest.Controller = GetControllerName(controller);
            messageBrokerRequest.Action = GetActionName(controller);

            messageBrokerRequest.WorkflowClassAssembly = string.Empty; // WorkflowClassAssembly is set by IProviderProducer (read from db tab MapperWebApiWorkflow)
            messageBrokerRequest.WorkflowClassName = string.Empty; // WorkflowClassName is set by IProviderProducer (read from db tab MapperWebApiWorkflow)
            messageBrokerRequest.AddWorkflowParameter(apiRequest.Body);

            messageBrokerRequest.IsAsync = apiRequest.IsAsync;

            messageBrokerRequest.UserContext = controller.UserContext;
            
            messageBrokerRequest.ClientIP = apiRequest.ClientIP;
            messageBrokerRequest.AppName = apiRequest.AppName;
            messageBrokerRequest.SessionID = apiRequest.SessionID;
            messageBrokerRequest.RequestID = apiRequest.RequestID;
            messageBrokerRequest.Version = apiRequest.Version;

            messageBrokerRequest.ReferenceId = apiRequest.ReferenceId;
            messageBrokerRequest.ReferenceValue = apiRequest.ReferenceValue;
            return messageBrokerRequest;
        }

        public static MessageBrokerResponse CallWorkflow(ApiControllerBase controller, MessageBrokerRequest messageBrokerRequest)
        {
            var messageBrokerResponse = controller.Producer.EnqueueMessage(messageBrokerRequest);
            HttpContext.Current.Items[HttpContextKeys.MSGPROVIDER] = messageBrokerResponse.MsgProvider;
            HttpContext.Current.Items[HttpContextKeys.MESSAGEID] = messageBrokerResponse.MessageId;
            return messageBrokerResponse;
        }

        public static ApiResponse<Tout> CallWorkflow<Tin, Tout>(ApiControllerBase controller, ApiRequest<Tin> apiRequest)
        {   
            MessageBrokerRequest messageBrokerRequest = CreateMessageBrokerRequest(controller, apiRequest);
            var response = CallWorkflow(controller, messageBrokerRequest);
            return GetApiresponseFromMessageBrokerResponse<Tout>(response);
        }

        public static ApiResponse<Tout> CallWorkflow<Tin, Tout>(ApiControllerBase controller, ApiRequest apiRequest, Tin body)
        {
            var apiRequestBody = new ApiRequest<Tin>(apiRequest, body);
            apiRequestBody.Body = body;
            return CallWorkflow<Tin, Tout>(controller, apiRequestBody);
        }

        public static void MockProducer(ApiControllerBase controller, IProviderProducer producer)
        {
            controller.Producer = producer;
        }

        public static void MockHttp(ApiController controller, HttpControllerContext httpControllerContext, HttpRequestMessage httpRequestMessage)
        {
            controller.ControllerContext = httpControllerContext;
            controller.Request = httpRequestMessage;
        }

        public static string GetControllerName(ApiController controller)
        {
            //controller.ControllerContext.ControllerDescriptor.ControllerName;
            return controller.GetType().Name.Replace("Controller", "");
        }

        public static string GetActionName(ApiController controller)
        {
            //return controller.ControllerContext.RouteData.Values["action"].ToStringEx(controller.ControllerContext.Request.Method.Method);
            return controller.ControllerContext.RouteData.Values["action"].ToStringEx();
        }

        public static string GetRequestUri(ApiController controller)
        {            
            return controller.Request.RequestUri.ToStringEx();
        }

        public static ApiRequest GetApiRequest(ApiControllerBase controller)
        {
            var apiRequest = new ApiRequest();

            if (controller.ControllerContext != null && controller.ControllerContext.Request != null)
            {
                apiRequest = new ApiRequest(controller.ControllerContext.Request);
            }

            return apiRequest;
        }

        public static ApiRequest GetApiRequest(ApiController controller)
        {
            var apiRequest = new ApiRequest();

            if (controller.ControllerContext != null && controller.ControllerContext.Request != null)
            {
                apiRequest = new ApiRequest(controller.ControllerContext.Request);
            }

            return apiRequest;
        }

        public static ApiRequest<T> GetApiRequest<T>(ApiControllerBase controller, T body)
        {
            var apiRequest = new ApiRequest<T>();

            if (controller.ControllerContext != null && controller.ControllerContext.Request != null)
            {
                apiRequest = new ApiRequest<T>(controller.ControllerContext.Request, body);
            }

            return apiRequest;
        }

        public static ApiRequest<T> GetApiRequest<T>(ApiController controller, T body)
        {
            var apiRequest = new ApiRequest<T>(controller.ControllerContext.Request, body);
            return apiRequest;
        }

        public static ApiResponse<T> GetApiresponseFromMessageBrokerResponse<T>(MessageBrokerResponse messageBrokerResponse)
        {
            var apiResponse = new ApiResponse<T>();
            if (messageBrokerResponse != null)
            {
                apiResponse.MessageId = messageBrokerResponse.MessageId;
                apiResponse.IsAsync = messageBrokerResponse.IsAsync;
                apiResponse.Success = messageBrokerResponse.Success;

                if (messageBrokerResponse.Error != null)
                {
                    apiResponse.SetMessageCode(messageBrokerResponse.Error.MessageCode);
                    apiResponse.ExceptionMessage = messageBrokerResponse.ResultSystemMessage;
                }
                
                apiResponse.Body = messageBrokerResponse.GetResultValue<T>();
            }
            return apiResponse;
        }
    }
}