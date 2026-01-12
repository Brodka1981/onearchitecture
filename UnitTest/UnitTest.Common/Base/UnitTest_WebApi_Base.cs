using Aruba;
using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Controllers.Auth;
using Aruba.Workflow.WebApi.Entities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Hosting;
using System.Web.Http.Routing;
using UnitTest.Common.Base;

namespace UnitTest.Common
{
    [TestClass]
    public class UnitTest_WebApi_Base
    {
        public string AuthToken { get; set; }

        public static string DefaultLogin = ConfigurationManager.AppSettings.Get("DefaultLogin");
        public static string DefaultPassword = ConfigurationManager.AppSettings.Get("DefaultPassword");
        public static string DefaultCompanyCode = ConfigurationManager.AppSettings.Get("DefaultCompanyCode");

        public static string DefaultLoginWebSol = ConfigurationManager.AppSettings.Get("DefaultLoginWebSol");
        public static string DefaultPasswordWebSol = ConfigurationManager.AppSettings.Get("DefaultPasswordWebSol");
        public static string DefaultCompanyCodeWebSol = ConfigurationManager.AppSettings.Get("DefaultCompanyCodeWebSol");

        public static string DefaultLoginWebSolOperator = ConfigurationManager.AppSettings.Get("DefaultLoginWebSolOperator");
        public static string DefaultPasswordWebSolOperator = ConfigurationManager.AppSettings.Get("DefaultPasswordWebSolOperator");
        public static string DefaultCompanyCodeWebSolOperator = ConfigurationManager.AppSettings.Get("DefaultCompanyCodeWebSolOperator");

        public static int DefaultContextUserIdAnagraficaWebSol = ConfigurationManager.AppSettings.Get("DefaultContextUserIdAnagraficaWebSol").ToInt(0);
        public static string DefaultContextUserSubjectCodeWebSol = ConfigurationManager.AppSettings.Get("DefaultContextUserSubjectCodeWebSol").ToStringEx();

        public static List<string> DefaultRequiredRoles
        {
            get
            {
                var s = ConfigurationManager.AppSettings.Get("DefaultRequiredRoles").ToStringEx();
                return s.Split(',').ToList().Where(x => !string.IsNullOrEmpty(x)).ToList();
            }
        }
        public static List<string> DefaultRequiredBrandCodes
        {
            get
            {
                var s = ConfigurationManager.AppSettings.Get("DefaultRequiredBrandCodes").ToStringEx();
                return s.Split(',').ToList().Where(x => !string.IsNullOrEmpty(x)).ToList();
            }
        }
        public static List<int> DefaultRequiredSubjectTypes
        {
            get
            {
                var s = ConfigurationManager.AppSettings.Get("DefaultRequiredSubjectTypes").ToStringEx();
                var arr = s.Split(',').ToList();
                var ret = new List<int>();
                foreach (var a in arr)
                {
                    if (!string.IsNullOrEmpty(a))
                    {
                        var i = a.ToIntNull();
                        if (i.HasValue)
                            ret.Add(i.Value);
                    }
                }
                return ret;
            }
        }

        public static List<string> DefaultRequiredRolesWebSol
        {
            get
            {
                var s = ConfigurationManager.AppSettings.Get("DefaultRequiredRolesWebSol").ToStringEx();
                return s.Split(',').ToList().Where(x => !string.IsNullOrEmpty(x)).ToList();
            }
        }
        public static List<string> DefaultRequiredBrandCodesWebSol
        {
            get
            {
                var s = ConfigurationManager.AppSettings.Get("DefaultRequiredBrandCodesWebSol").ToStringEx();
                return s.Split(',').ToList().Where(x => !string.IsNullOrEmpty(x)).ToList();
            }
        }
        public static List<int> DefaultRequiredSubjectTypesWebSol
        {
            get
            {
                var s = ConfigurationManager.AppSettings.Get("DefaultRequiredSubjectTypesWebSol").ToStringEx();
                var arr = s.Split(',').ToList();
                var ret = new List<int>();
                foreach (var a in arr)
                {
                    if (!string.IsNullOrEmpty(a))
                    {
                        var i = a.ToIntNull();
                        if (i.HasValue)
                            ret.Add(i.Value);
                    }
                }
                return ret;
            }
        }

        public UserAuthData DefaultUserAuthDataWebSol = new UserAuthData()
        {
            Login = DefaultLoginWebSol,
            Password = DefaultPasswordWebSol,
            CompanyCode = DefaultCompanyCodeWebSol,
            RequiredBrandCodes = DefaultRequiredBrandCodesWebSol,
            RequiredSubjectTypes = DefaultRequiredSubjectTypesWebSol,
            RequiredRoles = DefaultRequiredRolesWebSol,
        };

        public void ConfigureController<TController>(TController controller, HttpMethod httpMethod, string action) where TController : ApiControllerBase
        {
            string controllerName = ApiControllerHelper.GetControllerName(controller);
            var config = new HttpConfiguration();

            var request = new HttpRequestMessage(httpMethod, string.Format("http://api.aruba.it/{0}/{1}", controllerName, action));
            request.Properties[HttpPropertyKeys.HttpConfigurationKey] = config;

            var route = config.Routes.MapHttpRoute("DefaultApi", "api/{controller}/{action}/{id}");
            var routeData = new HttpRouteData(route, new HttpRouteValueDictionary { { "controller", controllerName }, { "action", action } });

            var controllerContext = new HttpControllerContext(config, routeData, request);
            controllerContext.ControllerDescriptor = new HttpControllerDescriptor(config, controllerName, typeof(TController));

            var httpRequest = new HttpRequest(null, request.RequestUri.ToString(), null);
            var httpResponse = new HttpResponse(new StringWriter());

            HttpContext.Current = new HttpContext(httpRequest, httpResponse);

            var rabbitProviderProducerUnitTest = new ProviderProducerUnitTest();
            ApiControllerHelper.MockProducer(controller, rabbitProviderProducerUnitTest);
            ApiControllerHelper.MockHttp(controller, controllerContext, request);
        }

        public ApiResponse<AuthResult> Authenticate<TController>(TController controller, UserAuthData userAuthData) where TController : ApiControllerBase
        {
            var apiRequest = new ApiRequest<UserAuthData>();
            apiRequest.IsAsync = false;
            apiRequest.AppName = "Unit Test";
            apiRequest.ClientIP = "127.0.0.1";
            apiRequest.SessionID = Guid.NewGuid().ToString();
            apiRequest.RequestID = Guid.NewGuid().ToString();

            apiRequest.Body = userAuthData;

            var controllerAuth = new Aruba.Workflow.WebApi.Controllers.Auth.AuthController();
            string controllerName = ApiControllerHelper.GetControllerName(controllerAuth);
            string action = "PostAuthorize";

            var config = new HttpConfiguration();

            string webApiUrl = ConfigurationManager.AppSettings["UrlWebApi"];
            if (!webApiUrl.EndsWith("/"))
                webApiUrl += "/";
            var request = new HttpRequestMessage(HttpMethod.Post, string.Format("{0}api/{1}/{2}", webApiUrl, controllerName, action));
            request.Properties[HttpPropertyKeys.HttpConfigurationKey] = config;
            apiRequest.SetToHttpRequestHeaders(request.Headers);

            var route = config.Routes.MapHttpRoute("DefaultApi", "api/{controller}/{action}/{id}");
            var routeData = new HttpRouteData(route, new HttpRouteValueDictionary { { "controller", controllerName }, { "action", action } });

            var controllerContext = new HttpControllerContext(config, routeData, request);
            controllerContext.ControllerDescriptor = new HttpControllerDescriptor(config, controllerName, typeof(AuthController));

            ApiControllerHelper.MockHttp(controllerAuth, controllerContext, request);

            var apiResponseAuth = controllerAuth.PostAuthorize(apiRequest.Body);
            Assert.IsTrue(apiResponseAuth.Success, "Web api authentication error: {0} - {1}", apiResponseAuth.ResultMessage, apiResponseAuth.ExceptionMessage);

            AuthToken = apiResponseAuth.Body.SsoToken;

            apiRequest.AuthToken = apiResponseAuth.Body.SsoToken;
            apiRequest.SetToHttpRequestHeaders(controller.Request.Headers);

            var apiResponse = controller.AuthenticateToken();
            Assert.IsTrue(apiResponse.Success, "Web api token authentication error, message: {0} - {1}", apiResponse.ResultMessage, apiResponse.ExceptionMessage);

            return apiResponseAuth;
        }

        public ApiResponse<AuthResult> AuthenticateLoginOnly(UserAuthData userAuthData, bool autoAssert = true)
        {
            var apiRequest = new ApiRequest<UserAuthData>();
            apiRequest.IsAsync = false;
            apiRequest.AppName = "Unit Test";
            apiRequest.ClientIP = "127.0.0.1";
            apiRequest.SessionID = Guid.NewGuid().ToString();
            apiRequest.RequestID = Guid.NewGuid().ToString();

            apiRequest.Body = userAuthData;
            var controllerAuth = new AuthController();
            string controllerName = ApiControllerHelper.GetControllerName(controllerAuth);
            string action = "PostAuthorize";

            var config = new HttpConfiguration();

            var request = new HttpRequestMessage(HttpMethod.Post, string.Format("http://localhost/api/{0}/{1}", controllerName, action));
            request.Properties[HttpPropertyKeys.HttpConfigurationKey] = config;
            apiRequest.SetToHttpRequestHeaders(request.Headers);

            var route = config.Routes.MapHttpRoute("DefaultApi", "api/{controller}/{action}/{id}");
            var routeData = new HttpRouteData(route, new HttpRouteValueDictionary { { "controller", controllerName }, { "action", action } });

            var controllerContext = new HttpControllerContext(config, routeData, request);
            controllerContext.ControllerDescriptor = new HttpControllerDescriptor(config, controllerName, typeof(AuthController));

            ApiControllerHelper.MockHttp(controllerAuth, controllerContext, request);
            //

            var apiResponseAuth = controllerAuth.PostAuthorize(apiRequest.Body);
            if (autoAssert)
                Assert.IsTrue(apiResponseAuth.Success, "Web api authentication error: {0}", apiResponseAuth.ResultMessage);

            AuthToken = apiResponseAuth.Body != null ? apiResponseAuth.Body.SsoToken : null;

            return apiResponseAuth;
        }

        public ApiResponse ValidateParameter<TController, Tin>(TController controller, Tin argument) where TController : ApiControllerBase
        {
            return controller.ValidateParameter(argument);
        }

        public ApiRequest GetDefaultApiRequest<TController>(TController controller, bool isAsync = false)
            where TController : ApiControllerBase
        {
            var apiRequest = new ApiRequest();
            apiRequest.AuthToken = AuthToken;

            apiRequest.IsAsync = isAsync;
            apiRequest.AppName = "Unit Test";
            apiRequest.ClientIP = "127.0.0.1";
            apiRequest.SessionID = Guid.NewGuid().ToString();
            apiRequest.RequestID = Guid.NewGuid().ToString();

            apiRequest.SetToHttpRequestHeaders(controller.Request.Headers);

            return apiRequest;
        }

        public ApiRequest<Tin> GetDefaultApiRequest<TController, Tin>(TController controller, bool isAsync = false)
            where TController : ApiControllerBase
            where Tin : new()
        {
            var apiRequest = new ApiRequest<Tin>();
            apiRequest.AuthToken = AuthToken;

            apiRequest.IsAsync = isAsync;
            apiRequest.AppName = "Unit Test";
            apiRequest.ClientIP = "127.0.0.1";
            apiRequest.SessionID = Guid.NewGuid().ToString();
            apiRequest.RequestID = Guid.NewGuid().ToString();
            apiRequest.Body = new Tin();

            apiRequest.SetToHttpRequestHeaders(controller.Request.Headers);

            return apiRequest;
        }

        public UserAuthData DefaultUserAuthData = new UserAuthData()
        {
            Login = DefaultLogin,
            Password = DefaultPassword,
            CompanyCode = DefaultCompanyCode,
            RequiredBrandCodes = DefaultRequiredBrandCodes,
            RequiredSubjectTypes = DefaultRequiredSubjectTypes,
            RequiredRoles = DefaultRequiredRoles,
        };

        public UserAuthData DefaultUserAuthDataWebSolOperator = new UserAuthData()
        {
            Login = DefaultLoginWebSolOperator,
            Password = DefaultPasswordWebSolOperator,
            CompanyCode = DefaultCompanyCodeWebSolOperator,
        };
    }

    [TestClass]
    public class UnitTest_WebApi_Base<TController> : UnitTest_WebApi_Base
        where TController : ApiControllerBase, new()
    {
        public TController Controller { get; private set; }

        public UnitTest_WebApi_Base()
        {
            Controller = new TController();
        }

        public void ConfigureController(HttpMethod httpMethod, string action)
        {
            ConfigureController(Controller, httpMethod, action);
        }

        public ApiResponse<AuthResult> Authenticate(UserAuthData userAuthData)
        {
            return Authenticate(Controller, userAuthData);
        }

        public ApiResponse ValidateParameter<Tin>(Tin argument)
        {
            return ValidateParameter(Controller, argument);
        }

        public ApiRequest<Tin> GetDefaultApiRequest<Tin>(bool isAsync = false) where Tin : new()
        {
            return GetDefaultApiRequest<TController, Tin>(Controller, isAsync);
        }

        public ApiRequest GetDefaultApiRequest(bool isAsync = false)
        {
            return GetDefaultApiRequest<TController>(Controller, isAsync);
        }
    }
}
