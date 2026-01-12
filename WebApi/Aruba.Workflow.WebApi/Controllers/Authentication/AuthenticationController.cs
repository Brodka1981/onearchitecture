using System.Configuration;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.ServiceReferences.CerberoSecService;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aruba.Workflow.WebApi.Entities;
using Aruba.Workflow.WebApi.Controllers.Authentication;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.ServiceReferences;
using LoginService = Aruba.ServiceReferences.LoginService;
using CerberoService = Aruba.ServiceReferences.CerberoService;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.WebApi.Controllers.Authentication
{
    public class AuthenticationController : ApiControllerBase
    {
        /// <summary>
        /// Posts the password reset request.
        /// </summary>
        /// <param name="passwordResetDetails">The password reset details.</param>
        /// <returns></returns>
        public ApiResponse PostPasswordResetRequestOldArch(DTO.PasswordResetDetailsOldArch passwordResetDetails)
        {
            ApiResponse response;

            try
            {
                response = ExecuteWorkflow<DTO.PasswordResetDetailsOldArch, bool>(passwordResetDetails, new PostPasswordResetRequestOldArchValidator(this));
            }
            catch (Exception e)
            {
                return new ApiResponse(MessageCodesAuthentication.ERR_AUTHENTICATION_PASSWORD_RESET_DETAILS_FETCH_FAILED)
                {
                    ExceptionMessage = e.Message
                };
            }

            return response;
        }

        public ApiResponse<ReadModel.PasswordResetRequestInfo> PostPasswordResetRequest(DTO.PasswordResetRequestDetails passwordResetRequestDetails)
        {
            return ExecuteWorkflow<DTO.PasswordResetRequestDetails, ReadModel.PasswordResetRequestInfo>(passwordResetRequestDetails, new PostPasswordResetRequestValidator(this));
        }
        
        public ApiResponse<ReadModel.PasswordResetInfo> PutPasswordReset(DTO.PasswordResetDetails passwordResetDetails)
        {
            var response = new ApiResponse<ReadModel.PasswordResetInfo>();
            var apiRequest = Helper.GetApiRequest();

            var clientIP = apiRequest.ClientIP;
            var newPassword = passwordResetDetails.NewPassword;

            try
            {
                var validator = new PutPasswordResetValidator(this);
                validator.Validate(passwordResetDetails);

                var readModelInterface = new AUTH_ReadModelInterface(UserContext);
                var passwordResetRequest = readModelInterface.GetPasswordResetRequestByToken(passwordResetDetails.RequestToken);
                var user = readModelInterface.GetUserByID(passwordResetRequest.UserID, UserContext.CompanyID);

                var userName = user.Username;
                var companyID = user.CompanyId;

                // The user is Anonymous when requesting a passord reset!  
                //if (userName.ToLowerInvariant() != apiRequest.ContextUsername.ToLowerInvariant())
                //{
                //    throw new WorkflowOperationException(MessageCodesAuthentication.ERR_AUTHENTICATION_USERNAME_NOT_MATCH);
                //}

                var modelInterface = new AUTH_ModelInterface(UserContext);
                modelInterface.SetPasswordResetRequestAsProcessed(passwordResetDetails.RequestToken, userName);

                var serviceManager = new ServiceManager();

                var cerberoSecService = serviceManager.GetCerberoSecService();
                var userPasswordResult = cerberoSecService.GetUserPassword(new GetUserPasswordRequest
                {
                    Authorization = new CerberoAuthorization
                    {
                        CerberoUsr = ConfigurationManager.AppSettings["CerberoSecUserName"],
                        CerberoKey = ConfigurationManager.AppSettings["CerberoSecUserPassword"]
                    },
                    Data = new GetUserPasswordRequestData
                    {
                        UserName = userName
                    },
                    IPRequest = clientIP
                }, companyID);

                if (!userPasswordResult.ResponseResult.Success)
                {
                    throw new InvalidOperationException(String.Format("Error while trying to get old customer password from CerberoSec: {0} - {1}",
                        userPasswordResult.ResponseResult.Result, userPasswordResult.ResponseResult.Message));
                }

                var cerberoService = serviceManager.GetCerberoService();
                var changePasswordResult = cerberoService.ChangePassword(new CerberoService.ChangePasswordRequest
                {
                    UserName = userName,
                    NewPassword = newPassword,
                    OldPassword = userPasswordResult.ResponseData.Password,
                    IPRequest = clientIP
                }, companyID);

                if (!changePasswordResult.ResponseResult.Success)
                {                    
                    switch (changePasswordResult.ResponseResult.Code)
                    {
                        case 1001:
                        case 2002:
                        case 2003:                            
                            throw new WorkflowOperationException(MessageCodesAuthentication.ERR_AUTHENTICATION_CHANGE_PWD_INVALID_PASSWORD_FORMAT);
                        case 1003:                                                        
                            throw new WorkflowOperationException(MessageCodesAuthentication.ERR_AUTHENTICATION_CHANGE_PWD_INVALID_PASSWORD_FORMAT);
                        case 2007:                            
                            throw new WorkflowOperationException(MessageCodesAuthentication.ERR_AUTHENTICATION_CHANGE_PWD_INVALID_TOKEN);
                        case 2004:
                            if (changePasswordResult.ResponseResult.Message.IndexOf("Depth password control not succedeed",StringComparison.OrdinalIgnoreCase ) > -1)                                
                                throw new WorkflowOperationException(MessageCodesAuthentication.ERR_AUTHENTICATION_CHANGE_PWD_SAME_OLD_PWD);
                            else
                                throw new WorkflowOperationException(MessageCodesAuthentication.ERR_AUTHENTICATION_CHANGE_PWD_INVALID_TOKEN);
                        default:
                             throw new InvalidOperationException(String.Format(
                                "Error while trying to change password in Cerbero service: {0} - {1}",
                                changePasswordResult.ResponseResult.Code,
                                changePasswordResult.ResponseResult.Message));
                    }
                    
                }

                string ssoToken = null;

                try
                {
                    var tokenReqest = new CerberoService.CreateUserSsoTokenRequest()
                    {
                        UserName = userName,
                        Password = newPassword,
                        IPRequest = clientIP
                    };
                    var tokenExpiry = Convert.ToInt32(ConfigurationManager.AppSettings["TokenExpiry"]);
                    var resultToken = cerberoService.CreateUserSsoTokenExpiry(tokenReqest, tokenExpiry, companyID);
                    if (resultToken.ResponseResult.Success)
                    {
                        var userAuthSsoToken = new DTO.UserAuthSsoToken();
                        userAuthSsoToken.CompanyCode = UserContext.CompanyCode;
                        userAuthSsoToken.Login = userName;
                        userAuthSsoToken.CerberoToken = resultToken.ResponseData.userSsoToken;

                        ssoToken = userAuthSsoToken.FormatSsoToken();
                    }
                }
                catch (Exception)
                {
                    // leave ssoToken null if call to Cerbero fails
                }

                response.Success = true;
                response.Body = new ReadModel.PasswordResetInfo {SsoToken = ssoToken};
            }
            catch (WorkflowOperationException e)
            {
                response.SetMessageCode(e.MessageCode);
                response.ExceptionMessage = e.SystemException.ToStringEx(null);
            }
            catch (Exception e)
            {
                response.SetMessageCode(MessageCodesAuthentication.ERR_AUTHENTICATION_CHANGE_PASSWORD_FAILED);
                response.ExceptionMessage = e.ToString();
            }

            return response;
            
        }

        /// <summary>
        /// Gets Logged User Info.
        /// </summary>
        /// <returns>LoggedUserInfo.</returns>
        public ApiResponse<ReadModel.LoggedUserInfo> GetLoggedUserInfo()
        {
            var response = new ApiResponse<ReadModel.LoggedUserInfo>();

            var apiRequest = Helper.GetApiRequest();
            if (apiRequest == null)
                return response;

            var readModelInterface = new AUTH_ReadModelInterface(UserContext);
            response.Body = readModelInterface.GetCustomerInfo(apiRequest.ContextUsername);
            response.Success = true;

            return response;
        }


        public ApiResponse<ReadModel.ChangePasswordResponse> PostChangePassword(DTO.ChangePasswordRequest changePasswordRequest)
        {
            var readModelInterface = new CUST_ReadModelInterface(UserContext);

            var response = new ApiResponse<ReadModel.ChangePasswordResponse>();

            if (readModelInterface.IsNewLogin(UserContext.UserName))
            {
                var changePasswordRequestInternal = new DTO.ChangePasswordRequestInternal()
                {
                    CompanyId = UserContext.CompanyID,
                    UserName = UserContext.UserName,
                    NewPassword = changePasswordRequest.NewPassword
                };

                response = ExecuteWorkflow<Business.DTO.ChangePasswordRequestInternal, ReadModel.ChangePasswordResponse>(changePasswordRequestInternal);
            }
            else
            {
                response.SetMessageCode(MessageCodesCustomer.ERR_CANT_CHANGE_PASSWORD);
            }

            if (response.Success)
            {
                readModelInterface.SetLoginDatiAggiuntiviToFalse(UserContext.UserName);
            }

            return response;

        }

    }
}