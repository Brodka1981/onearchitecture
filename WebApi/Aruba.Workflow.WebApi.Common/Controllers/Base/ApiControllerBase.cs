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
using Aruba.Business.DTO.Enums;
using Aruba.Workflow.WebApi.Entities;
using Aruba.Workflow.WebApi.Common.Attributes;
using Aruba.Log;
using System.Net.Http.Headers;
using System.Net;
using System.Text;
using System.Configuration;
using Aruba.Managment.DAL;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.CerberoService;
using Aruba.Managment.DAL.ReadDAL;
using Aruba.Interfaces.ReadModel;
using Aruba.Interfaces.Common;
using ReadModel = Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;
using Aruba.Business.DTO;
using Enyim.Caching.Configuration;
using Aruba.ServiceReferences.CerberoSecService;
using Aruba.Workflow.WebApi.Common.Helpers;
using Aruba.Interfaces.Common.Extensions;

namespace Aruba.Workflow.WebApi.Common.Controllers.Base
{
    [AuthorizeUser]
    [ParameterValidator]
    public abstract class ApiControllerBase : ApiController
    {
        private IProviderProducer _producer;
        public IProviderProducer Producer
        {
            get { return _producer ?? (_producer = new Producer()); }
            set
            {
                _producer = value;
            }
        }

        private ApiControllerHelper _helper;
        public ApiControllerHelper Helper
        {
            get { return _helper ?? (_helper = new ApiControllerHelper(this)); }
        }

        public DTO.UserAuthSsoToken UserAuthSsoToken
        {
            get
            {
                if (HttpContext.Current != null && HttpContext.Current.Items.Contains(HttpContextKeys.USERAUTHSSOTOKEN))
                {
                    return HttpContext.Current.Items[HttpContextKeys.USERAUTHSSOTOKEN] as DTO.UserAuthSsoToken;
                }
                return null;
            }
        }

        private UserContext _userContext;
        public UserContext UserContext
        {
            get
            {
                if (_userContext == null)
                {
                    if (HttpContext.Current != null && HttpContext.Current.Items.Contains(HttpContextKeys.USERCONTEXT))
                    {
                        _userContext = HttpContext.Current.Items[HttpContextKeys.USERCONTEXT] as UserContext;
                    }
                }
                return _userContext;
            }
            set
            {
                _userContext = value;
                HttpContext.Current.Items[HttpContextKeys.USERCONTEXT] = _userContext;
            }
        }

        public bool IsAdmin
        {
            get
            {
                if (UserContext != null && (UserContext.SubjectType == SubjectType.Company || UserContext.SubjectType == SubjectType.Platform))
                    return true;

                return false;
            }
        }

        public bool IsOperator
        {
            get
            {
                if (UserContext != null && (UserContext.SubjectType == SubjectType.Company || UserContext.SubjectType == SubjectType.Platform))
                    return true;

                return false;
            }
        }

        public bool IsCustomer
        {
            get
            {
                if (UserContext != null && (UserContext.SubjectType == SubjectType.Customer))
                    return true;

                return false;
            }
        }


        [System.Web.Http.NonAction]
        public static void SetContext(DTO.UserAuthSsoToken userAuthSsoToken, UserContext userContext)
        {
            HttpContext.Current.Items[HttpContextKeys.USERAUTHSSOTOKEN] = userAuthSsoToken;
            HttpContext.Current.Items[HttpContextKeys.USERCONTEXT] = userContext;
        }

        [System.Web.Http.NonAction]
        public ApiResponse<Tout> ExecuteWorkflow<Tin, Tout>(Tin value, ApiControllerValidatorBase<Tin> validator = null, int? referenceId = null, string referenceValue = null, bool? isAsync = null)
        {
            var apiResponse = new ApiResponse<Tout>();
            try
            {
                // GET REQUEST
                var apiRequest = Helper.GetApiRequest(value);
                apiRequest.ReferenceId = referenceId;
                apiRequest.ReferenceValue = referenceValue;
                if(isAsync.HasValue)
                    apiRequest.IsAsync = isAsync.Value;

                //// VALIDATE FORMAL PARAMETER (See --> ParameterValidatorAttribute)
                
                // CUSTOM VALIDATE
                if (validator != null)
                    validator.Validate(apiRequest);

                // CALL MESSAGE / WORKFLOW
                return Helper.CallWorkflow<Tin, Tout>(apiRequest);
            }
            catch (WorkflowOperationException wex)
            {
                apiResponse = new ApiResponse<Tout>(wex.MessageCode);
                apiResponse.ExceptionMessage = wex.SystemException != null ? wex.SystemException.ToString() : null;
                return apiResponse;
            }
            catch (Exception ex)
            {
                apiResponse = new ApiResponse<Tout>(MessageCodesSystem.ERR_SYS_WEBAPI);
                apiResponse.ExceptionMessage = ex.ToString();
                return apiResponse;
            }
        }


        [System.Web.Http.NonAction]
        public ApiResponse<Tout> ExecuteWorkflowEx<Tin, Tout>(Tin value, string workflowClassAssembly, string workflowClassName, bool isAsync, ApiControllerValidatorBase<Tin> validator = null, int? referenceId = null, string referenceValue = null, bool? isVolatile = null, string queueName = null)
        {
            var apiResponse = new ApiResponse<Tout>();
            try
            {
                // GET REQUEST
                var apiRequest = Helper.GetApiRequest(value);
                apiRequest.IsAsync = isAsync;
                apiRequest.ReferenceId = referenceId;
                apiRequest.ReferenceValue = referenceValue;

                // VALIDATE FORMAL PARAMETER
                var apiResponseValidate = ValidateParameter(value);
                if (!apiResponseValidate.Success)
                {
                    apiResponse = new ApiResponse<Tout>(apiResponseValidate);
                    return apiResponse;
                }

                // CUSTOM VALIDATE
                if (validator != null)
                    validator.Validate(apiRequest);

                // CALL MESSAGE / WORKFLOW
                MessageBrokerRequest messageBrokerRequest = Helper.CreateMessageBrokerRequest(apiRequest);
                messageBrokerRequest.WorkflowClassAssembly = workflowClassAssembly;
                messageBrokerRequest.WorkflowClassName = workflowClassName;
                messageBrokerRequest.IsVolatile = isVolatile;
                messageBrokerRequest.QueueConfigName = queueName;
                var response = Helper.CallWorkflow(messageBrokerRequest);
                return ApiControllerHelper.GetApiresponseFromMessageBrokerResponse<Tout>(response);
            }
            catch (WorkflowOperationException wex)
            {
                apiResponse = new ApiResponse<Tout>(wex.MessageCode);
                apiResponse.ExceptionMessage = wex.SystemException != null ? wex.SystemException.ToString() : null;
                return apiResponse;
            }
            catch (Exception ex)
            {
                apiResponse = new ApiResponse<Tout>(MessageCodesSystem.ERR_SYS_WEBAPI);
                apiResponse.ExceptionMessage = ex.ToString();
                return apiResponse;
            }
        }

        protected override void Initialize(HttpControllerContext controllerContext)
        {
            base.Initialize(controllerContext);
        }

        [System.Web.Http.NonAction]
        public ApiResponse ValidateParameter(object actionArgument)
        {
            var controllerName = ApiControllerHelper.GetControllerName(this);
            var actionName = ApiControllerHelper.GetActionName(this);
            var requestUri = ApiControllerHelper.GetRequestUri(this);

            var apiResponse = new ApiResponse();
            apiResponse.Success = true;

            if (actionArgument == null)
                return apiResponse;

            try
            {
                var apiRequest = Helper.GetApiRequest();
                
                var validationResultSummary = ApiControllerValidatorBase.ValidateParameter(this, actionArgument);
                if (!validationResultSummary.Success)
                {
                    apiResponse.Success = false;
                    apiResponse.SetMessageCode(MessageCodesSystem.VLD_SYS_WEBAPI_VALIDATION_FAILED);
                    apiResponse.ValidationResultSummary = validationResultSummary;                    
                        
                    //if (apiResponse.ValidationResultSummary != null)
                    //{
                    //    Logger.Log(LoggingLevel.Error, 
                    //        new LogModel(apiResponse.ValidationResultSummary.GetInfoDetails(),
                    //            controllerName,actionName,requestUri,apiRequest));
                    //}

                    return apiResponse;
                }
            }
            catch (Exception ex)
            {
                apiResponse.Success = false;
                apiResponse.SetMessageCode(MessageCodesSystem.VLD_SYS_WEBAPI_VALIDATION_FAILED);
                apiResponse.ExceptionMessage = ex.ToString();
            }

            return apiResponse;
        }

        [System.Web.Http.NonAction]
        public ApiResponse ValidateParameters(List<object> actionArguments)
        {
            var apiResponse = new ApiResponse();
            apiResponse.Success = true;

            foreach (var actionArgument in actionArguments)
            {
                apiResponse = ValidateParameter(actionArgument);

                if (!apiResponse.Success)
                    return apiResponse;
            }

            return apiResponse;
        }

        [System.Web.Http.NonAction]
        public ApiResponse<ReadModel.AuthResult> AuthenticateToken()
        {
            var apiRequest = ApiControllerHelper.GetApiRequest(this);
            UserAuthSsoToken userAuthSsoToken = GetUserAuthSsoTokenFromAuthorizationHeader();
            var authResult = Authenticate(this, null, userAuthSsoToken, false, apiRequest.ClientIP);
            return authResult;
        }






        [System.Web.Http.NonAction]
        public static ApiResponse<ReadModel.AuthResult> Authenticate(ApiController apiController, DTO.UserAuthData userAuthData, UserAuthSsoToken userAuthSsoToken, bool isLoginInitialization, string clientIP)
        {   
            var response = new ApiResponse<ReadModel.AuthResult>() { Success = false };
            var authResult = new ReadModel.AuthResult();

            AUTH_ReadModelInterface authReadInterface = null;
            CONF_ReadModelInterface confReadInterface = null;
            UserContext userContext = null;
            List<ReadModel.AUTH.UserRole> userRoles = new List<ReadModel.AUTH.UserRole>();
            List<ReadModel.OperationAuthorization> operationAuthorizations = new List<ReadModel.OperationAuthorization>();
            List<ReadModel.CacheManager> cacheManagers = new List<ReadModel.CacheManager>();

            bool skipCerberoCheckToken = false;
            bool authCacheFound = false;

            try
            {
                // TRANSLATE LOGIN FROM PROVIDER TO ARUBA LOGIN
                if (isLoginInitialization && userAuthData != null && !string.IsNullOrEmpty(userAuthData.Provider))
                {
                    if (userAuthData.Provider.Equals(ReadModel.AUTH.AuthProviders.AuthProvider_Cloud, StringComparison.InvariantCultureIgnoreCase) 
                     || userAuthData.Provider.Equals(ReadModel.AUTH.AuthProviders.AuthProvider_Cloud_Reseller_Customer, StringComparison.InvariantCultureIgnoreCase))
                    {
                        string arubaLogin = null;
                        if (userAuthData.Provider.Equals(ReadModel.AUTH.AuthProviders.AuthProvider_Cloud, StringComparison.InvariantCultureIgnoreCase)) {
                            arubaLogin = CheckLogin_Provider_Cloud(userAuthData, clientIP);
                        }
                        else {
                            arubaLogin = CheckLogin_Provider_Cloud_Reseller_Customer(userAuthData, clientIP);
                        }
                        
                        var providerLogin = userAuthData.Login;
                        userAuthData.Login = arubaLogin;
                        userAuthData.Password = null;

                        var cerberoToken = CreateCerberoUserToken(userAuthData, clientIP);

                        userAuthSsoToken = userAuthData.GetUserAuthSsoToken(cerberoToken, providerLogin);

                        skipCerberoCheckToken = false;
                    }
                }
                //
                
                if (userAuthSsoToken != null)
                {
                    userAuthData = userAuthSsoToken.GetUserAuthData(userAuthData);
                }
                else if (userAuthData != null)
                {
                    userAuthSsoToken = userAuthData.GetUserAuthSsoToken(null);
                }

                if (userAuthData == null)
                {
                    response.Success = false;
                    response.SetMessageCode(MessageCodeAuth.AUTH_LOGIN_KO);
                    response.ExceptionMessage = "UserAuthData does not exist";
                    return response;
                }
            }
            catch (CloudAccountSuspendedException ex)
            {
                response.Success = false;
                response.SetMessageCode(MessageCodeAuth.AUTH_LOGIN_KO_ACCOUNT_SUSPENDED);
                response.ExceptionMessage = ex.ToString();
                return response;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.SetMessageCode(MessageCodeAuth.AUTH_LOGIN_KO);
                response.ExceptionMessage = ex.ToString();
                return response;
            }

            // FORMAL CHECK
            if (string.IsNullOrEmpty(userAuthData.Login) || userAuthData.Login.StartsWith("-"))
            {
                response.Success = false;
                response.SetMessageCode(MessageCodeAuth.AUTH_LOGIN_KO);
                response.ExceptionMessage = string.Format("Login {0} formaly invalid", userAuthData.Login);
                return response;
            }
            
            // AUTH CACHE
            if (!isLoginInitialization)
            {
                var authCache = ExternalCacheManager.GetAuthCache(userAuthSsoToken);
                if (authCache != null)
                {
                    authCacheFound = true;

                    if (authCache.IsExpired)
                    {
                        authCache = null;
                    }
                    else
                    {
                        userContext = authCache.UserContext;
                        userRoles = authCache.UserRoles;
                        skipCerberoCheckToken = true;
                        HttpContext.Current.Items[HttpContextKeys.AUTHCACHEUSED] = true;
                    }
                }
            }

            // GET USER CONTEXT
            try
            {
                if (userContext == null)
                    userContext = ModelInterfaceBase.GetUserContext(userAuthData.CompanyCode, userAuthData.Login);

                if (userContext == null)
                {
                    response.Success = false;
                    response.SetMessageCode(MessageCodeAuth.AUTH_LOGIN_KO);
                    response.ExceptionMessage = "Company does not exist";
                    return response;
                }

                if (!string.IsNullOrEmpty(userContext.UserName))
                {
                    userAuthData.Login = userContext.UserName;
                    userAuthSsoToken.Login = userContext.UserName;
                }

                userContext.Provider = userAuthSsoToken.Provider;
                userContext.ProviderLogin = userAuthSsoToken.ProviderLogin;

                authReadInterface = new AUTH_ReadModelInterface(userContext);
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.SetMessageCode(MessageCodeAuth.AUTH_LOGIN_KO);
                response.ExceptionMessage = ex.ToString();
                return response;
            }

            // GET CACHEMANAGER INFO
            try
            {
                if (isLoginInitialization)
                {
                    confReadInterface = new CONF_ReadModelInterface(userContext);
                    cacheManagers = confReadInterface.GetCacheManager(null, userContext.CompanyCode, userContext.ParentCompanyBrandCode);
                    var cacheManager = cacheManagers.Where(x => x.CacheName.Equals(InternalCacheManager.CacheName_Sys_RolesAndOperations, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();
                    InternalCacheManager.ReloadCache_Sys_RolesAndOperations(cacheManager);
                }
            }
            catch { }

            // LOGIN CERBERO
            ReadModel.AuthLoginCerberoResult loginCerberoResult = null;
            try
            {
                if (!skipCerberoCheckToken)
                {
                    loginCerberoResult = LoginCerbero(userContext, userAuthData, userAuthSsoToken, clientIP);
                    userAuthSsoToken.CerberoToken = loginCerberoResult.Token;

                }
            }
            catch (Exception ex)
            {
                if (isLoginInitialization)
                {
                    response.Success = false;
                    response.SetMessageCode(MessageCodeAuth.AUTH_LOGIN_KO);
                    response.ExceptionMessage = ex.ToString();
                    return response;
                }
                else
                {
                    response.Success = false;
                    response.SetMessageCode(MessageCodeAuth.AUTH_TOKEN_KO);
                    response.ExceptionMessage = ex.ToString();
                    return response;
                }
            }

            // GET USER ROLES
            try
            {
                if (userRoles == null || userRoles.Count == 0)
                {
                    if (userContext.UserID.HasValue)
                        userRoles = authReadInterface.GetUserRoles(userContext.UserID.Value);
                    else
                        userRoles = authReadInterface.GetUserRolesByName("Customer");

                    if (userRoles == null)
                        userRoles = new List<Business.ReadModel.AUTH.UserRole>();
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.SetMessageCode(MessageCodeAuth.AUTH_LOGIN_KO);
                response.ExceptionMessage = ex.ToString();
                return response;
            }

            // CHECK USER CONTEXT
            try
            {
                if (userContext.UserStatus.HasValue && userContext.UserStatus != 1)
                {
                    response.Success = false;
                    response.SetMessageCode(MessageCodeAuth.AUTH_LOGIN_KO);
                    response.ExceptionMessage = "User is not Active";
                    return response;
                }
                if (userContext.SubjectStatusID.HasValue && userContext.SubjectStatusID != 1)
                {
                    response.Success = false;
                    response.SetMessageCode(MessageCodeAuth.AUTH_LOGIN_KO);
                    response.ExceptionMessage = "Subject is not Active";
                    return response;
                }
                if (userContext.CompanyStatusID != 1)
                {
                    response.Success = false;
                    response.SetMessageCode(MessageCodeAuth.AUTH_LOGIN_KO);
                    response.ExceptionMessage = "Company is not Active";
                    return response;
                }

                if (isLoginInitialization)
                {
                    if (userAuthData.RequiredBrandCodes != null && userAuthData.RequiredBrandCodes.Count > 0)
                    {
                        if (!userAuthData.RequiredBrandCodes.Contains(userContext.ParentCompanyBrandCode))
                        {
                            response.Success = false;
                            response.SetMessageCode(MessageCodeAuth.AUTH_LOGIN_KO);
                            response.ExceptionMessage = "User is not of required brand";
                            return response;
                        }
                    }

                    if (userAuthData.RequiredSubjectTypes != null && userAuthData.RequiredSubjectTypes.Count > 0)
                    {
                        if (!userAuthData.RequiredSubjectTypes.Contains(userContext.SubjectTypeID.GetValueOrDefault()))
                        {
                            response.Success = false;
                            response.SetMessageCode(MessageCodeAuth.AUTH_LOGIN_KO);
                            response.ExceptionMessage = "User is not of required subject type";
                            return response;
                        }
                    }

                    if (userAuthData.RequiredRoles != null && userAuthData.RequiredRoles.Count > 0)
                    {
                        if (!userAuthData.RequiredRoles.Intersect(userRoles.Select(x => x.RoleName)).Any())
                        {
                            response.Success = false;
                            response.SetMessageCode(MessageCodeAuth.AUTH_LOGIN_KO);
                            response.ExceptionMessage = "User not contain required roles";
                            return response;
                        }
                    }

                    string checkRequirementsMessage = "";
                    if (!CheckRequirements(userAuthData, userContext, out checkRequirementsMessage))
                    {
                        response.Success = false;
                        response.SetMessageCode(MessageCodeAuth.AUTH_LOGIN_KO);
                        response.ExceptionMessage = checkRequirementsMessage;
                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.SetMessageCode(MessageCodeAuth.AUTH_LOGIN_KO);
                response.ExceptionMessage = ex.ToString();
                return response;
            }

            // CHECK WEBAPI PERMISSION
            try
            {
                if (!isLoginInitialization && apiController != null)
                {
                    var apiControllerName = ApiControllerHelper.GetControllerName(apiController);
                    var apiActionName = ApiControllerHelper.GetActionName(apiController);
                    var isOperationAuthorized = authReadInterface.IsOperationAuthorized(apiControllerName, apiActionName, userRoles);
                    if (!isOperationAuthorized)
                    {
                        response.Success = false;
                        response.SetMessageCode(MessageCodeAuth.AUTH_FORBIDDEN);
                        response.ExceptionMessage = string.Format("Operation {0}\\{1} not authorized to {2}", apiControllerName, apiActionName, userAuthData.Login);
                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.SetMessageCode(MessageCodeAuth.AUTH_LOGIN_KO);
                response.ExceptionMessage = ex.ToString();
                return response;
            }

            // GET OPERATION AUTHORIZATION INFO
            try
            {
                if (isLoginInitialization && userAuthData.IncludePermissions.GetValueOrDefault(true))
                {
                    operationAuthorizations = authReadInterface.GetOperationAuthorizationsByUserRoles(userRoles);
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.SetMessageCode(MessageCodeAuth.AUTH_LOGIN_KO);
                response.ExceptionMessage = ex.ToString();
                return response;
            }
            
            // RESULT AND CONTEXT
            try
            {
                // TODO: Encrypt
                authResult.SsoToken = userAuthSsoToken.FormatSsoToken();
                authResult.Login = userAuthSsoToken.Login;
                authResult.Provider = userAuthSsoToken.Provider;
                authResult.ProviderLogin = userAuthSsoToken.ProviderLogin;
                authResult.SubjectCode = userContext.SubjectCode;
                authResult.SubjectTypeID = userContext.SubjectTypeID;
                authResult.OperationAuthorizations = operationAuthorizations;
                authResult.CacheManagerInfo = cacheManagers;
                authResult.IsPasswordChangeSuggested = loginCerberoResult?.IsPasswordChangeSuggested;
                response.Body = authResult;

                userContext.UseCache = true;

                ApiControllerBase.SetContext(userAuthSsoToken, userContext);

                if (isLoginInitialization || !authCacheFound)
                {
                    ExternalCacheManager.SetAuthCache(userAuthSsoToken, userContext, userRoles);
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.SetMessageCode(MessageCodeAuth.AUTH_LOGIN_KO);
                response.ExceptionMessage = ex.ToString();
                return response;
            }

            response.Success = true;
            return response;
        }

        [System.Web.Http.NonAction]
        private static ReadModel.AuthLoginCerberoResult LoginCerbero(UserContext userContext, DTO.UserAuthData userAuthData, DTO.UserAuthSsoToken userAuthSsoToken, string clientIP)
        {   
            var serviceManager = new ServiceManager();
            var cerberoService = serviceManager.GetCerberoService();

            if (userAuthSsoToken != null && !string.IsNullOrEmpty(userAuthSsoToken.CerberoToken))
            {
                var requestSsoToken = new CheckUserSsoTokenRequest()
                {
                    UserName = userAuthSsoToken.Login,
                    SsoToken = userAuthSsoToken.CerberoToken,
                    IPRequest = clientIP
                };

                var responseSsoToken = cerberoService.CheckUserSsoToken(requestSsoToken, userContext.CompanyCerberoCompanyId.GetValueOrDefault());

                if (responseSsoToken.ResponseResult.Success)
                {
                    return new ReadModel.AuthLoginCerberoResult { Token = userAuthSsoToken.CerberoToken };
                }
                else
                {
                    throw new Exception(string.Format("Cerbero.CheckUserSsoToken: {0}", responseSsoToken.ResponseResult.Message));
                }
            }
            else
            {
                var loginRequest = new CheckLoginRequest()
                {
                    UserName = userAuthData.Login,
                    Password = userAuthData.Password,
                    IPRequest = clientIP
                };

                var resultLogin = cerberoService.CheckLogin(loginRequest, userContext.CompanyCerberoCompanyId.GetValueOrDefault());
                if (resultLogin.ResponseResult.Success)
                {
                    var tokenReqest = new CreateUserSsoTokenRequest()
                    {
                        UserName = userAuthData.Login,
                        Password = userAuthData.Password,
                        IPRequest = clientIP
                    };

                    int tokenExpiryMinutes = ConfigurationManager.AppSettings.Get(Consts.TOKEN_EXPIRY).ToInt(30);
                    var resultToken = cerberoService.CreateUserSsoTokenExpiry(tokenReqest, tokenExpiryMinutes, userContext.CompanyCerberoCompanyId.GetValueOrDefault());

                    if (resultToken.ResponseResult.Success)
                    {
                        return new ReadModel.AuthLoginCerberoResult
                        {
                            Token = resultToken.ResponseData.userSsoToken,
                            IsPasswordChangeSuggested = resultLogin.ResponseData?.ChangePasswordSuggested
                        };
                    }
                    else
                    {
                        throw new Exception(string.Format("Cerbero.CreateUserSsoTokenExpiry: {0}", resultToken.ResponseResult.Message));
                    }
                }
                else
                {
                    throw new Exception(string.Format("Cerbero.CheckLogin: {0}", resultLogin.ResponseResult.Message));
                }
            }
        }

        [System.Web.Http.NonAction]
        private static string CheckLogin_Provider_Cloud(DTO.UserAuthData userAuthData, string clientIP)
        {
            var technorailReadInterface = new TECHNO_CLOUD_ReadModelInterface(null);
            var cloudComputing = technorailReadInterface.GetClodComputingByUserName(userAuthData.Login);
            if (cloudComputing == null)
            {
                throw new Exception(string.Format("Invalid cloud login: {0}", userAuthData.Login));
            }

            //In agreement with the Cloud Legacy Team, it was decided to use the new version of the WsAdminMaster.ValidateUser service to authenticate "normal" and "reseller" Cloud users regardless of the Company
            var serviceManager = new ServiceManager();
            var wsAdminService = serviceManager.GetWsAdminMasterClient();
            var result = wsAdminService.ValidateUser(userAuthData.Login, userAuthData.Password, clientIP);
            if (result.Success && result.Value != null && !string.IsNullOrEmpty(result.Value.UserExternalID))
            {
                return result.Value.UserExternalID;
            }
            //Cloud Account Suspended
            else if (result.ResultCode == -998)
            {
                //throw new CloudAccountSuspendedException(string.Format("Cloud Account Suspended: {0} - {1}", result.ResultCode, result.ResultMessage));
                throw new CloudAccountSuspendedException($"Cloud Account {userAuthData.Login} Suspended: {result.ResultCode} - {result.ResultMessage}");
            }
            else
            {
                //throw new Exception(string.Format("Invalid cloud login: {0} - {1}", result.ResultCode, result.ResultMessage));
                throw new Exception($"Invalid cloud login: {userAuthData.Login} - {result.ResultCode} - {result.ResultMessage}");

            }
        }

        [System.Web.Http.NonAction]
        private static string CheckLogin_Provider_Cloud_Reseller_Customer(DTO.UserAuthData userAuthData, string clientIP)
        {
            var technorailReadInterface = new TECHNO_CLOUD_ReadModelInterface(null);
            var cloudComputing = technorailReadInterface.GetClodComputingByUserName(userAuthData.Login);
            if (cloudComputing != null)
            {
                throw new Exception(string.Format("Invalid cloud reseller's customer login: {0} - {1}", userAuthData.Login, "it is included in Technorail.CloudComputing table"));
            }

            var serviceManager = new ServiceManager();
            var wsAdminService = serviceManager.GetWsAdminMasterClient();
            var result = wsAdminService.ValidateUser(userAuthData.Login, userAuthData.Password, clientIP);
            if (result.Success && result.Value != null && !string.IsNullOrEmpty(result.Value.ArubaReference))
            {
                return result.Value.ArubaReference;
            }
            //Cloud Account Suspended
            else if (result.ResultCode == -998)
            {
                //throw new CloudAccountSuspendedException(string.Format("Cloud Account Suspended: {0} - {1}", result.ResultCode, result.ResultMessage));
                throw new CloudAccountSuspendedException($"Cloud Account {userAuthData.Login} Suspended: {result.ResultCode} - {result.ResultMessage}");
            }
            else
            {
                //throw new Exception(string.Format("Invalid cloud reseller's customer login: {0} - {1}", result.ResultCode, result.ResultMessage));
                throw new CloudAccountSuspendedException($"Invalid cloud reseller's customer login: {userAuthData.Login} - {result.ResultCode} - {result.ResultMessage}");

            }
        }

        [System.Web.Http.NonAction]
        private static string CreateCerberoUserToken(DTO.UserAuthData userAuthData, string clientIP)
        {
            int companyID = Consts.Aruba_CerberoCompanyId;

            // Get user pwd (TODO: implement new method in cerbero CreateUserToken without pwd)
            var serviceManager = new ServiceManager();
            var cerberoSecService = serviceManager.GetCerberoSecService();
            var getUserPasswordRequest = cerberoSecService.GetUserPassword(new GetUserPasswordRequest
            {
                Authorization = new CerberoAuthorization
                {
                    CerberoUsr = ConfigurationManager.AppSettings["CerberoSecUser"],
                    CerberoKey = ConfigurationManager.AppSettings["CerberoSecKey"]
                },
                Data = new GetUserPasswordRequestData
                {
                    UserName = userAuthData.Login
                },
                IPRequest = clientIP
            },
            companyID);
            if (!getUserPasswordRequest.ResponseResult.Success)
            {
                throw new Exception(String.Format("Unable to create User Token CreateUserToken: {0} - {1}", getUserPasswordRequest.ResponseResult.Result, getUserPasswordRequest.ResponseResult.Message));
            }

            // Get user token (TODO: implement new method in cerbero CreateUserToken without pwd)
            var createUserSsoTokenRequest = new CreateUserSsoTokenRequest()
            {
                UserName = userAuthData.Login,
                Password = getUserPasswordRequest.ResponseData.Password,
                IPRequest = clientIP,
            };
            var tokenExpiry = ConfigurationManager.AppSettings.Get("TokenExpiry").ToInt(120);
            var cerberoService = serviceManager.GetCerberoService();
            var resultToken = cerberoService.CreateUserSsoTokenExpiry(createUserSsoTokenRequest, tokenExpiry, companyID);
            
            if (resultToken.ResponseResult.Success)
            {
                return resultToken.ResponseData.userSsoToken;
            }
            else
            {
                throw new Exception(string.Format("CreateUserToken, Cerbero.CreateUserSsoTokenExpiry: {0}", resultToken.ResponseResult.Message));
            }
        }

        [System.Web.Http.NonAction]
        private DTO.UserAuthSsoToken GetUserAuthSsoTokenFromAuthorizationHeader()
        {
            AuthenticationHeaderValue authenticationHeaderValue = Request.Headers.Authorization;
            if (authenticationHeaderValue != null && !String.IsNullOrWhiteSpace(authenticationHeaderValue.Parameter))
            {
                return GetUserAuthSsoTokenFromString(authenticationHeaderValue.Parameter);
            }
            return null;
        }

        [System.Web.Http.NonAction]
        public static DTO.UserAuthSsoToken GetUserAuthSsoTokenFromString(string ssoAuthToken)
        {
            // TODO: Decript
            try
            {
                //ssoAuthToken = Encoding.ASCII.GetString(Convert.FromBase64String(ssoAuthToken));
                //return JsonSerializer.StringToObject<DTO.UserAuthSsoToken>(ssoAuthToken);
                return UserAuthSsoToken.FromSsoToken(ssoAuthToken);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodeAuth.AUTH_TOKEN_KO, ex);
            }
        }

        [System.Web.Http.NonAction]
        public ApiResponse<ReadModel.AuthResult> GetAuthResultFromTokenString(string authTokenString)
        {
            var userAuthSsoToken = GetUserAuthSsoTokenFromString(authTokenString);
            return GetAuthResultFromToken(userAuthSsoToken);
        }

        [System.Web.Http.NonAction]
        private static bool CheckRequirements(UserAuthData userAuthData, UserContext userContext, out string message)
        {
            message = "";
            if (userAuthData != null && userContext != null && userAuthData.Requirements != null && userAuthData.Requirements.Count > 0)
            {
                // CLOUD.COMPANIES
                var requiredCloudCompanies = userAuthData.Requirements.GetValueListInt("CLOUD.COMPANIES");
                if (requiredCloudCompanies != null && requiredCloudCompanies.Count > 0)
                {
                    var readInterface = new TECHNO_CLOUD_ReadModelInterface(userContext);
                    var cloudComputing = readInterface.GetActiveCloudComputing(userContext.IDLoginTechnorail.GetValueOrDefault(-1));

                    if (cloudComputing == null)
                    {
                        return true;
                    }
                    else if (!requiredCloudCompanies.Contains(cloudComputing.CompanyID.GetValueOrDefault(-1)) && !requiredCloudCompanies.Contains(cloudComputing.ParentCompanyId.GetValueOrDefault(-1)))
                    {   
                        message = string.Format("CheckRequirements - Company {0} not match companies requirements ({1})", cloudComputing.CompanyID, string.Join(", ", requiredCloudCompanies));
                        return false;
                    }
                }
                //

            }
            return true;
        }
        

        [System.Web.Http.NonAction]
        public ApiResponse<ReadModel.AuthResult> GetAuthResultFromToken(UserAuthSsoToken userAuthSsoToken)
        {
            var apiRequest = ApiControllerHelper.GetApiRequest(this);
            var apiResponse = Authenticate(null, null, userAuthSsoToken, true, apiRequest.ClientIP);
            return apiResponse;
        }

        [System.Web.Http.NonAction]
        protected void CheckOwnerDataCompany(string requestCompanyCode)
        {
            if (UserContext == null)
            {
                throw new WorkflowOperationException(MessageCodeOwnerData.ERR_OWNER_DATA_AUTH_ERROR, "UserContext is null");
            }

            var checkOwnerDataResponse = UserContext.CheckOwnerDataCompany(requestCompanyCode);

            if (checkOwnerDataResponse == null || !checkOwnerDataResponse.Success)
            {
                throw new WorkflowOperationException(checkOwnerDataResponse.MessageCode, checkOwnerDataResponse.ExceptionMessage);
            }
        }

        [System.Web.Http.NonAction]
        protected void CheckOwnerDataCompanySubject(string requestCompanyCode, string requestSubjectCode)
        {
            if (UserContext == null)
            {
                throw new WorkflowOperationException(MessageCodeOwnerData.ERR_OWNER_DATA_AUTH_ERROR, "UserContext is null");
            }

            var checkOwnerDataResponse = UserContext.CheckOwnerDataCompanySubject(requestCompanyCode, requestSubjectCode);

            if (checkOwnerDataResponse == null || !checkOwnerDataResponse.Success)
            {
                throw new WorkflowOperationException(checkOwnerDataResponse.MessageCode, checkOwnerDataResponse.ExceptionMessage);
            }
        }

        [System.Web.Http.NonAction]
        protected void CheckOwnerDataCompanyUser(string requestCompanyCode, string requestUserName)
        {
            if (UserContext == null)
            {
                throw new WorkflowOperationException(MessageCodeOwnerData.ERR_OWNER_DATA_AUTH_ERROR, "UserContext is null");
            }

            var checkOwnerDataResponse = UserContext.CheckOwnerDataCompanyUser(requestCompanyCode, requestUserName);

            if (checkOwnerDataResponse == null || !checkOwnerDataResponse.Success)
            {
                throw new WorkflowOperationException(checkOwnerDataResponse.MessageCode, checkOwnerDataResponse.ExceptionMessage);
            }
        }

        [System.Web.Http.NonAction]
        protected string GetCerberoUserTokenForLogin(string userLogin, string clientIP)
        {
            DTO.UserAuthData uad = new UserAuthData() { Login = userLogin };

            string tkn = CreateCerberoUserToken(uad, clientIP);

            UserAuthSsoToken ssoTkn = new UserAuthSsoToken()
            {
                CerberoToken = tkn,
                Login = userLogin,
                CompanyCode = ConfigurationManager.AppSettings["DefaultCompanyCode"]
            };

            //Authenticating user
            var authResult = Authenticate(null, null, ssoTkn, true, clientIP);
            if (authResult.Success)
            {
                return authResult.Body.SsoToken;
            }
            else
            {
                throw new Exception(authResult.ExceptionMessage);
            }
        }
    }
}