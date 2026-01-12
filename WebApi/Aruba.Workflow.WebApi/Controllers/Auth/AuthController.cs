using System.Linq;
using System.Web;
using System.Web.Caching;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences.CerberoService;
using Aruba.Workflow.WebApi.Common;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Configuration;
using System.Web.Http;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.Business.DTO.Enums;
using System.Collections.Generic;
using Aruba.Interfaces.Common;

namespace Aruba.Workflow.WebApi.Controllers.Auth
{
    public class AuthController : ApiController
    {   
        /// <summary>
        /// Creates a new authentication token based on input credentials.
        /// </summary>
        /// <param name="value">The authentication credentials.</param>
        /// <returns>The authentication result, including the token.</returns>
        public ApiResponse<ReadModel.AuthResult> PostAuthorize([FromBody]DTO.UserAuthData value)
        {
            var apiRequest = ApiControllerHelper.GetApiRequest(this, value);
            return ApiControllerBase.Authenticate(this, value, null, true, apiRequest.ClientIP);
        }

        public ApiResponse<ReadModel.AuthResult> PostAuthorizeFromToken([FromBody]DTO.UserAuthSsoToken value)
        {
            var apiRequest = ApiControllerHelper.GetApiRequest(this, value);
            return ApiControllerBase.Authenticate(this, null, value, true, apiRequest.ClientIP);
        }

        public ApiResponse<ReadModel.AuthResult> PostAuthorizeFromTokenString([FromBody]string ssoAuthToken)
        {
            var value = ApiControllerBase.GetUserAuthSsoTokenFromString(ssoAuthToken);
            var apiRequest = ApiControllerHelper.GetApiRequest(this, value);
            return ApiControllerBase.Authenticate(this, null, value, true, apiRequest.ClientIP);
        }
    }
}
