using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Net;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Hosting;
using System.Web.Http.Routing;
using System.Text;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Aruba.Workflow.WebApi.Common.Controllers.Base;


namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTestPrivateWebApiBase : UnitTest.Common.UnitTest_WebApi_Base
    {      
        
        public void ConfigureController<TController>(TController controller, HttpMethod httpMethod, string action) 
            where TController : ApiController
        {
            string controllerName = ApiControllerHelper.GetControllerName(controller);
            var config = new HttpConfiguration();

            var request = new HttpRequestMessage(httpMethod, 
                string.Format("http://localhost/api/{0}/{1}", controllerName, action));

            request.Properties[HttpPropertyKeys.HttpConfigurationKey] = config;
            
            //apiRequest.SetToHttpRequestHeaders(request.Headers);

            var route = config.Routes.MapHttpRoute("DefaultApi", "api/{controller}/{action}/{id}");
            var routeData = new HttpRouteData(route, new HttpRouteValueDictionary { { "controller", controllerName }, { "action", action } });

            var controllerContext = new HttpControllerContext(config, routeData, request);
            controllerContext.ControllerDescriptor = new HttpControllerDescriptor(config, controllerName, typeof(TController));

            var httpRequest = new HttpRequest(null, request.RequestUri.ToString(), null);
            var httpResponse = new HttpResponse(new StringWriter());

            HttpContext.Current = new HttpContext(httpRequest, httpResponse);

            ApiControllerHelper.MockHttp(controller, controllerContext, request);
        }

   
    }
}
