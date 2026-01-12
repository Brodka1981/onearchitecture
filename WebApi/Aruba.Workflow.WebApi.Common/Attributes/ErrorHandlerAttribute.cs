using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http.Filters;
using System.Net.Http;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Log;

namespace Aruba.Workflow.WebApi.Common.Attributes
{
    public class ErrorHandlerAttribute : ExceptionFilterAttribute // ActionFilterAttribute
    {
        public override void OnException(HttpActionExecutedContext actionExecutedContext)
        {
            base.OnException(actionExecutedContext);
            
            if (actionExecutedContext.Exception != null)
            {
                //Logger.Log(LoggingLevel.Error, new LogModel(actionExecutedContext));

                var wex = actionExecutedContext.Exception as WorkflowOperationException;
                var ex = actionExecutedContext.Exception;

                var apiResponse = new ApiResponse();
                apiResponse.Success = false;

                if (wex != null)
                {
                    apiResponse.SetMessageCode(wex.MessageCode);
                    apiResponse.ExceptionMessage = wex.SystemException != null ? wex.SystemException.ToString() : null;
                }
                else
                {
                    apiResponse.SetMessageCode(MessageCodesSystem.ERR_SYS_WEBAPI);
                    apiResponse.ExceptionMessage = ex.ToString();
                }

                var response = actionExecutedContext.Request.CreateResponse<ApiResponse>(System.Net.HttpStatusCode.OK, apiResponse);
                actionExecutedContext.Response = response;
            }
        }

        //public override void OnActionExecuted(HttpActionExecutedContext actionExecutedContext)
        //{
        //    base.OnActionExecuted(actionExecutedContext);                       
             
        //    if (actionExecutedContext.Exception != null)
        //    {

        //        Logger.Log(LoggingLevel.Error, new LogModel(actionExecutedContext));

        //        var wex = actionExecutedContext.Exception as WorkflowOperationException;
        //        var ex = actionExecutedContext.Exception;

        //        var apiResponse = new ApiResponse();
        //        apiResponse.Success = false;
                
        //        apiResponse.ResultCode = wex != null ? wex.Code : "";
        //        apiResponse.ResultMessage = wex != null ? wex.Message : ex.Message;
                
        //        var response = actionExecutedContext.Request.CreateResponse<ApiResponse>(System.Net.HttpStatusCode.OK, apiResponse);
        //        actionExecutedContext.Response = response;
                
        //    }
             
        //}
        
    }
}
