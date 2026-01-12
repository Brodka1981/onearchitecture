using Aruba.Business.DTO;
using Aruba.Business.DTO.ProcedureInterne.ChangeDataNoAuthOnline.TransactionsOperation;
using Aruba.Interfaces.Helpers.KeyCloak;
using Aruba.ServiceReferences;
using Newtonsoft.Json;
using System;
using System.Configuration;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Aruba.Workflow.Operator.RequestChangeDataNoAuth.Common
{
    public class ChangeDataNoAuthOnline_TransactionInterface
    {

        private string _apiUrlBase;
        private string _accessToken;

        public ChangeDataNoAuthOnline_TransactionInterface(string apiUrlBase, string accessToken)
        {
            _apiUrlBase = apiUrlBase;
            _accessToken = accessToken;
            ServiceManager.SetApplicationTls();
        }

        public CreateTransactionResp CreateTransaction(CreateTransactionReq value)
        {
            var createTransaction_URL = CombinePath("/createTransaction");
            using (var httpClient = new HttpClient())
            {
                var json = JsonConvert.SerializeObject(value, Formatting.Indented);
                var data = new StringContent(json, Encoding.UTF8, "application/json");
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
                var httpResponse = httpClient.PostAsync(createTransaction_URL, data).Result;
                var jsonResp = JsonConvert.DeserializeObject<CreateTransactionResp>(httpResponse.Content.ReadAsStringAsync().Result);
                if (jsonResp != null)
                {
                    return jsonResp;
                }
            }
            return null;
        }
        public DeleteTransactionResp DeleteTransaction(DeleteTransactionReq value)
        {
            try
            {
                var DeleteTransactionUrl = CombinePath("/deleteTransaction");
                using (var httpClient = new HttpClient())
                {
                    var json = JsonConvert.SerializeObject(value);
                    var data = new StringContent(json, Encoding.UTF8, "application/json");
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
                    DeleteTransactionResp jsonResp;
                    var httpResponse = httpClient.PostAsync(DeleteTransactionUrl, data).Result;
                    if(httpResponse.StatusCode  == System.Net.HttpStatusCode.NotFound){
                        jsonResp = new DeleteTransactionResp { StatusCode = httpResponse.StatusCode };
                        return jsonResp;
                    }
                     
                    jsonResp = JsonConvert.DeserializeObject<DeleteTransactionResp>(httpResponse.Content.ReadAsStringAsync().Result);
                    if (jsonResp != null)
                    {
                        return jsonResp;
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }


            return null;
        }

        public bool SetIdsTransactionStatus(string callBackUrl, RequestIdsTransactionStatus value)
        {
            try
            {
                callBackUrl = callBackUrl.Replace("{TransactionId}", value.TransactionId.ToString());
                callBackUrl = callBackUrl.Replace("{transactionStatus}", value.TransactionStatus);
                callBackUrl = callBackUrl.Replace("{transactionType}", value.TransactionType);

                using (var httpClient = new HttpClient())
                {
                    var json = JsonConvert.SerializeObject(value);
                    // Create the content for the POST request. If you need to send data in the body, you can use StringContent.
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    // Make the POST request
                    var httpResponse = httpClient.PostAsync(callBackUrl, content).Result;
                    var jsonResp = JsonConvert.DeserializeObject<bool>(httpResponse.Content.ReadAsStringAsync().Result);
                    return jsonResp;

                }
            }
            catch (Exception)
            {
                return false;
            }
        }
        private string CombinePath(string methodPath)
        {
            var baseUrl = new UriBuilder(_apiUrlBase);
            baseUrl.Path += methodPath;

            return baseUrl.ToString().Replace(":443", "");
        }

    }
}

