using System.Data.Entity.Core.EntityClient;
using System.Net;
using System.Net.Http;
using System.Security.Authentication;
using Aruba.Managment.DAL;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.CerberoService;
using Aruba.ServiceReferences.LoginService;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Configuration;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Collections.Generic;
using Aruba.Log;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.WebApi.Common.Attributes
{

    public class AuthorizeUserAttribute : AuthorizeAttribute
    {
        public string Permission { get; set; }

        public override void OnAuthorization(HttpActionContext actionContext)
        {
            var controller = actionContext.ControllerContext.Controller as ApiControllerBase;
            if (controller == null)
                return;

            var apiResponse = controller.AuthenticateToken();
            if (!apiResponse.Success)
            {
                //var message = string.Format("{0} - {1}", apiResponse.ResultMessage, apiResponse.ExceptionMessage);
                //var isForbidden = !string.IsNullOrEmpty(apiResponse.ResultCode) && apiResponse.ResultCode == MessageCodeAuth.AUTH_FORBIDDEN.Code;
                //actionContext.Response = CreateErrorResponse(actionContext.Request, message, isForbidden);
                actionContext.Response = CreateErrorResponse(actionContext.Request, apiResponse);
            }
        }

        protected override void HandleUnauthorizedRequest(HttpActionContext actionContext)
        {
            actionContext.Response = CreateErrorResponse(actionContext.Request, "Authorization error", true);
        }

        private HttpResponseMessage CreateErrorResponse(HttpRequestMessage request, string errorMessage, bool isForbidden)
        {
            return request.CreateResponse<ApiResponse>(System.Net.HttpStatusCode.OK, new ApiResponse(isForbidden ? MessageCodeAuth.AUTH_FORBIDDEN : MessageCodeAuth.AUTH_TOKEN_KO) { ExceptionMessage = errorMessage });
        }

        private HttpResponseMessage CreateErrorResponse(HttpRequestMessage request, ApiResponse<ReadModel.AuthResult> apiResponse)
        {
            return request.CreateResponse(System.Net.HttpStatusCode.OK, apiResponse);
        }

    }
}
