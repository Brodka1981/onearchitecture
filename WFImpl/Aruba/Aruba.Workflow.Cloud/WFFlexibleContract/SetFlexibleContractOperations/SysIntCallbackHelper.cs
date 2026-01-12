using Aruba.Business.ReadModel;
using Aruba.Interfaces.Helpers.KeyCloak;
using System.Configuration;
using System.Net.Http;
using System.Text;

namespace Aruba.Workflow.Cloud.SetFlexibleContractOperations
{

    public static class SysIntCallbackHelper
    {
        private static readonly KeyCloakInterface _keyCloakInterface;
        private static readonly string _sysIntBaseUrl;


        static SysIntCallbackHelper()
        {
            _sysIntBaseUrl = ConfigurationManager.AppSettings["FlexibleContracts.SysInt.ApiBaseUrl"];

            var apiUrlBase = ConfigurationManager.AppSettings["FlexibleContracts.KeyCloak.ApiBaseUrl"];
            var clientId = ConfigurationManager.AppSettings["FlexibleContracts.KeyCloak.ClientId"];
            var clientSecret = ConfigurationManager.AppSettings["FlexibleContracts.KeyCloak.ClientSecret"];
            _keyCloakInterface = new KeyCloakInterface(apiUrlBase, clientId, clientSecret);
        }

        public static HttpResponseMessage DoCallback(SysIntDTO sysIntDTO)
        {
            if (string.IsNullOrWhiteSpace(_sysIntBaseUrl))
                return null;

            using (var httpClient = new HttpClient())
            {
                var json = JsonSerializer.ObjectToString(sysIntDTO);
                var stringContent = new StringContent(json, UnicodeEncoding.UTF8, "application/json");

                httpClient.DefaultRequestHeaders.Clear();
                httpClient.DefaultRequestHeaders.Add("Authorization", string.Format("Bearer {0}", _keyCloakInterface.GetAccessToken(true)));

                var response = httpClient.PostAsync(_sysIntBaseUrl, stringContent).GetAwaiter().GetResult();
                return response;
            }
        }
    }
}
