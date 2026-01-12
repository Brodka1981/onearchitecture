using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Log
{
    public class WebApiMessageHandlersLogger : DelegatingHandler
    {
        protected override System.Threading.Tasks.Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, System.Threading.CancellationToken cancellationToken)
        {
            Task task = null;
            LogInfo logRequest = null;

            if (Logger.LogEnabled)
                logRequest = Logger.LogRequest(request, out task);

            var response = base.SendAsync(request, cancellationToken);

            if (Logger.LogEnabled)
                Logger.LogResponse(response.Result, logRequest, task);

            return response;
        }
    }
}
