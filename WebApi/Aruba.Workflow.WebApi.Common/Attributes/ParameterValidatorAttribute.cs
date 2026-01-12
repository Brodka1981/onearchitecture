using System.Threading;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Client;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using System.Web.Http.Controllers;
using Aruba.Workflow.WebApi.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System.Web.Http.Filters;


namespace Aruba.Workflow.WebApi.Common.Attributes
{
    public class ParameterValidatorAttribute : ActionFilterAttribute
    {   
        public override void OnActionExecuting(HttpActionContext actionContext)
        {
            if (actionContext.ControllerContext.Controller is ApiControllerBase)
            {
                if (actionContext.Request.Method == HttpMethod.Get)
                    return;

                var controller = actionContext.ControllerContext.Controller as ApiControllerBase;

                if (controller != null)
                {
                    var apiResponse = controller.ValidateParameters(actionContext.ActionArguments.Select(x => x.Value).ToList());
                    if (!apiResponse.Success)
                    {
                        var response = actionContext.Request.CreateResponse<ApiResponse>(System.Net.HttpStatusCode.OK, apiResponse);
                        actionContext.Response = response;
                    }
                }
            }
        }
    }

}
