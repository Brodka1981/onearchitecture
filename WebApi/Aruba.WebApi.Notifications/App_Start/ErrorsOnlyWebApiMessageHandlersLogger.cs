using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Dispatcher;
using System.Web.Http.Hosting;
using Aruba.Log;

namespace Aruba.WebApi.Notifications.App_Start
{
    public class ErrorsOnlyWebApiMessageHandlersLogger : DelegatingHandler
    {
        private static void TryGetControllerAction(HttpRequestMessage request, out string controller, out string action)
        {
            try
            {
                var config = request.GetConfiguration();
                var routeData = config.Routes.GetRouteData(request);
                var controllerContext = new HttpControllerContext(config, routeData, request);

                request.Properties[HttpPropertyKeys.HttpRouteDataKey] = routeData;
                controllerContext.RouteData = routeData;

                // get controller type
                var controllerDescriptor = new DefaultHttpControllerSelector(config).SelectController(request);
                controller = controllerDescriptor.ControllerName;
                controllerContext.ControllerDescriptor = controllerDescriptor;

                // get action name
                var actionMapping = new ApiControllerActionSelector().SelectAction(controllerContext);
                action = actionMapping.ActionName;

            }
            catch
            {
                controller = null;
                action = null;
            }
        }

        public ErrorsOnlyWebApiMessageHandlersLogger(HttpConfiguration httpConfiguration)
        {
            InnerHandler = new HttpControllerDispatcher(httpConfiguration);
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            //log solo in caso di errore

            Task task = null;
            LogInfo logRequest = null;

            if (Logger.LogEnabled)
                logRequest = Logger.LogRequest(request, out task);

            var response = await base.SendAsync(request, cancellationToken);

            if (Logger.LogEnabled)
            {
                var responseToLog = response;

                if (response.IsSuccessStatusCode)
                {
                    //rimuovo il content per fare in modo che non venga loggato
                    responseToLog = new HttpResponseMessage()
                    {
                        StatusCode = response.StatusCode,
                        Content = new StringContent("[redacted]")
                    };
                }

                Logger.LogResponse(responseToLog, logRequest, task);
            }

            return response;
        }
    }
}