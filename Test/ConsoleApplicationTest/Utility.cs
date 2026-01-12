using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Client;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences.AnagraficaService;
using Aruba.ServiceReferences.CerberoService;
using Aruba.ServiceReferences.LoginService;
using Aruba.WebApi.Client;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace ConsoleApplicationTest
{
    partial class Program
    {
        // UTILITY
        private static DTO.UserAuthData GetUserAuthData(string login, string password, string companyCode, List<string> requiredBrandCodes, List<int> requiredSubjectTypes, List<string> requiredRoles, string provider = null)
        {
            var userAuthData = new DTO.UserAuthData();
            userAuthData.Login = login;
            userAuthData.Password = password;
            userAuthData.CompanyCode = companyCode;
            userAuthData.RequiredBrandCodes = requiredBrandCodes;
            userAuthData.RequiredSubjectTypes = requiredSubjectTypes;
            userAuthData.RequiredRoles = requiredRoles;
            userAuthData.Provider = provider;
            return userAuthData;
        }

        private static ApiRequest GetApiRequestNew()
        {
            string clientIP = "127.0.0.1";
            string appName = "ConsoleApplicationTest";
            string sessionID = Guid.NewGuid().ToString();
            string version = "0.1.23";

            // AUTHENTICATE & GET TOKEN
            var apiRequest = new ApiRequest();
            apiRequest.ClientIP = clientIP;
            apiRequest.AppName = appName;
            apiRequest.SessionID = Guid.NewGuid().ToString();
            apiRequest.Version = version;

            return apiRequest;
        }

        private static ApiRequest<T> GetApiRequestNew<T>(T body)
        {
            var apiRequest = GetApiRequestNew();
            var apiRequestRet = new ApiRequest<T>(apiRequest, body);
            return apiRequestRet;
        }


        private static ApiRequest LoginAndGetApiRequest(DTO.UserAuthData userAuthData)
        {
            var apiRequestAuth = GetApiRequestNew<DTO.UserAuthData>(userAuthData);

            var apiResponseAuth = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).Authenticate(apiRequestAuth);
            if (!apiResponseAuth.Success)
                throw new Exception(apiResponseAuth.ResultMessage);

            var apiRequest = GetApiRequestNew();
            apiRequest.AuthToken = apiResponseAuth.Body.SsoToken;
            return apiRequest;
        }

        private static ApiRequest LoginAndGetApiRequest(string login, string password, string companyCode, List<string> requiredBrandCodes, List<int> requiredSubjectTypes, List<string> requiredRoles)
        {
            var userAuthData = GetUserAuthData(login, password, companyCode, requiredBrandCodes, requiredSubjectTypes, requiredRoles);
            return LoginAndGetApiRequest(userAuthData);
        }

        private static ApiRequest<T> LoginAndGetApiRequest<T>(DTO.UserAuthData userAuthData)
        {
            var apiRequest = LoginAndGetApiRequest(userAuthData);
            var apiRequestRet = new ApiRequest<T>(apiRequest);
            return apiRequestRet;
        }

        private static ApiRequest<T> LoginAndGetApiRequest<T>(string login, string password, string companyCode, List<string> requiredBrandCodes, List<int> requiredSubjectTypes, List<string> requiredRoles, string provider = null)
        {
            var userAuthData = GetUserAuthData(login, password, companyCode, requiredBrandCodes, requiredSubjectTypes, requiredRoles, provider);
            return LoginAndGetApiRequest<T>(userAuthData);
        }


        private static string LoginCerberoAndGetToken(int cerberoCompanyID, string login, string password, string clientIP)
        {
            var serviceManager = new ServiceManager();
            var cerberoService = serviceManager.GetCerberoService();

            var loginRequest = new CheckLoginRequest()
            {
                UserName = login,
                Password = password,
                IPRequest = clientIP
            };

            var resultLogin = cerberoService.CheckLogin(loginRequest, cerberoCompanyID);
            if (resultLogin.ResponseResult.Success)
            {
                var tokenReqest = new CreateUserSsoTokenRequest()
                {
                    UserName = login,
                    Password = password,
                    IPRequest = clientIP
                };

                int tokenExpiry = Convert.ToInt32(ConfigurationManager.AppSettings[Consts.TOKEN_EXPIRY]);
                var resultToken = cerberoService.CreateUserSsoTokenExpiry(tokenReqest, tokenExpiry, cerberoCompanyID);

                if (resultToken.ResponseResult.Success)
                {
                    return resultToken.ResponseData.userSsoToken;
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

        public static class Consts
        {
            public static readonly string TOKEN_EXPIRY = "TokenExpiry";
            public static readonly string CERBERO_USER_NAME = "CerberoUserName";
            public static readonly string CERBERO_USER_PASSWORD = "CerberoUserPassword";
        }

        public class ServiceManager
        {
            public WSCerberoClient GetCerberoService()
            {   
                var cerberoService = new WSCerberoClient();
                cerberoService.ClientCredentials.UserName.UserName = ConfigurationManager.AppSettings[Consts.CERBERO_USER_NAME];
                cerberoService.ClientCredentials.UserName.Password = ConfigurationManager.AppSettings[Consts.CERBERO_USER_PASSWORD];

                return cerberoService;
            }

            public LoginSoapClient GetLoginService()
            {
                return new LoginSoapClient();
            }

            public AnagraficaSoapClient GetAnagraficaService()
            {
                return new AnagraficaSoapClient();
            }


        }

        // Test Event Internal

        //private static MessageBrokerResponse CallWorkflowViaRabbit<Tin>(string workflowClassAssembly, string workflowClassName, Tin par, string companyCode, string userName)
        //{
        //    var messageBrokerRequest = new MessageBrokerRequest();
        //    messageBrokerRequest.WorkflowClassAssembly = workflowClassAssembly;
        //    messageBrokerRequest.WorkflowClassName = workflowClassName;
        //    messageBrokerRequest.ClientIP = "127.0.0.1";
        //    messageBrokerRequest.AppName = "ConsoleApplicationTest";

        //    messageBrokerRequest.UserContext = ModelInterfaceBase.GetUserContext(companyCode, userName);

        //    messageBrokerRequest.SessionID = Guid.NewGuid().ToString();
        //    messageBrokerRequest.RequestID = Guid.NewGuid().ToString();
        //    messageBrokerRequest.Controller = "";
        //    messageBrokerRequest.Action = "";
        //    messageBrokerRequest.QueueConfigName = "";

        //    messageBrokerRequest.IsAsync = false;
            
        //    messageBrokerRequest.AddWorkflowParameter<Tin>(par);

        //    var response = new Producer().EnqueueMessage(messageBrokerRequest);

        //    return response;
        //}

        //private static MessageBrokerResponse SendEventViaRabbit(EventBase evt)
        //{
        //    return CallWorkflowViaRabbit("Aruba.Workflow", "Aruba.Workflow.WFEvent.WFSendEvent", evt, evt.CompanyCode, evt.UserName);
        //}

    }
}
