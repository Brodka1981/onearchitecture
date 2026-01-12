using Aruba.Log;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Web;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace Aruba.Workflow.WebApi.Common.Attributes
{
    public class LogAttribute : ActionFilterAttribute
    {

        public LogAttribute()
        {

        }

        public override void OnActionExecuted(HttpActionExecutedContext actionExecutedContext)
        {
            base.OnActionExecuted(actionExecutedContext);

            //LoggingLevel loggingLevel;

            //ApiResponse apiResponse;
            //if (actionExecutedContext.Response.TryGetContentValue<ApiResponse>(out apiResponse))
            //{
            //    if (apiResponse.Success)
            //    {
            //        loggingLevel = LoggingLevel.Info;
            //    }
            //    else
            //    {
            //        loggingLevel = LoggingLevel.Error;
            //    }
            //}
            //else
            //{
            //    if (actionExecutedContext.Exception == null)
            //    {
            //        loggingLevel = LoggingLevel.Info;
            //    }
            //    else
            //    {
            //        loggingLevel = LoggingLevel.Error;
            //    }
            //}

            //Logger.Log(loggingLevel, new LogModel(actionExecutedContext, apiResponse));
        }

        public override void OnActionExecuting(HttpActionContext actionContext)
        {
            base.OnActionExecuting(actionContext);
        }

    }


}
