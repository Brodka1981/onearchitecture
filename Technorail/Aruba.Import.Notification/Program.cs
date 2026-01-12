using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.WebApi.Client;
using Aruba.Workflow.WebApi.Entities;

namespace Aruba.Import.Notification
{
    class Program
    {
        private const string DEDICATEDSERVERS = "dedicatedservers";
        private const string VPSSERVERS = "vpsservers";
        private const string HOUSING = "housing";

        private static void Main(string[] args)
        {
            var serversKind = new List<string> {DEDICATEDSERVERS, VPSSERVERS, HOUSING};
            var selectedServers = new List<string>();
            
            if (args == null)
            {
                selectedServers = serversKind;
            }
            else
            {
                var serverArgs = args.ToList();
                serverArgs.ForEach(x => x.ToLower());

                selectedServers = serverArgs.Intersect(serversKind).ToList();
            }

            try
            {
                PostNotifications(selectedServers);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: {0}", ex.Message);
            }
        }

        static void PostNotifications(IEnumerable<string> selectedServers)
        {
            //create request
            var apiRequest = new ApiRequest<List<DedicatedServer>>
            {
                ClientIP = ConfigurationManager.AppSettings["clientIP"],
                AppName = ConfigurationManager.AppSettings["appName"]
            };

            ApiResponse<Dictionary<int, bool>> result;
            var caller = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common);

            foreach (var selectedServer in selectedServers)
            {
                switch (selectedServer)
                {
                    case DEDICATEDSERVERS:
                        apiRequest.Body = GetGotifications(1);
                        break;
                    case VPSSERVERS:
                        apiRequest.Body = GetGotifications(2);
                        break;
                    case HOUSING:
                        apiRequest.Body = GetGotifications(3);
                        break;
                }

                //call webApi service
                result = caller.CallWebApiPost<List<DedicatedServer>, Dictionary<int, bool>>(apiRequest, "notifications", "PostNotificationEvents", null, 500);

                if (!result.Success)
                    throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static List<DedicatedServer> GetGotifications(int serverType)
        {
            var technorailModel =
                new TECHNORAIL_ReadModelInterface(
                    ConfigurationManager.ConnectionStrings["ArubaTechnorail"].ConnectionString,
                    ConfigurationManager.ConnectionStrings["ArubaTechnorail"].ProviderName);


            return technorailModel.GetDedicatedServers(serverType);//new List<DedicatedServer> { technorailModel.GetDedicatedServers(serverType)[0], technorailModel.GetDedicatedServers(serverType)[1] };
        }
    }
}

