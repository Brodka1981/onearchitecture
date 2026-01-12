using Aruba.Business.DTO;
using Aruba.Business.DTO.ProcedureInterne.ChangeDataNoAuthOnline.TransactionsOperation;
using Aruba.Interfaces.Helpers.KeyCloak;
using Aruba.ServiceReferences;
using Newtonsoft.Json;
using System;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Aruba.Workflow.Operator.RequestChangeDataNoAuth.Common
{
    public class ChangeDataNoAuthOnline_ciamInterface
    {

        private string _apiUrlBase;
        private string _accessToken;

        public ChangeDataNoAuthOnline_ciamInterface(string apiUrlBase, string accessToken)
        {
            _apiUrlBase = apiUrlBase;
            _accessToken = accessToken;
            ServiceManager.SetApplicationTls();
        }

        public ResponseCambioDatiPEC Set_Contact(RequestChangeDataPEC value)
        {
            var createTransaction_URL = CombinePath("/post");

            using (var httpClient = new HttpClient())
            {
                var json = JsonConvert.SerializeObject(value, Formatting.Indented);
                var data = new StringContent(json, Encoding.UTF8, "application/json");
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
                var httpResponse = httpClient.PostAsync(createTransaction_URL, data).Result;

                ResponseCambioDatiPEC jsonResp;

                try
                {
                    jsonResp = JsonConvert.DeserializeObject<ResponseCambioDatiPEC>(httpResponse.Content.ReadAsStringAsync().Result);
                        
                    jsonResp.Success = httpResponse.StatusCode.Equals(HttpStatusCode.OK);
                }
                catch(Exception ex)
                {
                    jsonResp = new ResponseCambioDatiPEC()
                    {
                        Success = false,
                        Errors =  new System.Collections.Generic.List<CambioDatiPecError>()
                        {
                            new CambioDatiPecError()
                            {
                                Message = ex.Message,
                                DetailedMessage = ex.ToString()
                            }
                        }
                    };
                }
                
                return jsonResp;
            }
        }

        //public ResponseCambioDatiPEC Get_Contact(RequestChangeContactGet value)
        //{
        //    var createTransaction_URL = CombinePath("/get");

        //    using (var httpClient = new HttpClient())
        //    {
        //        var json = JsonConvert.SerializeObject(value, Formatting.Indented);
        //        var data = new StringContent(json, Encoding.UTF8, "application/json");
        //        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
        //        var httpResponse = httpClient.GetAsync(createTransaction_URL).Result;

        //        var jsonResp = JsonConvert.DeserializeObject<ResponseCambioDatiPEC>(httpResponse.Content.ReadAsStringAsync().Result);
        //        if (jsonResp != null)
        //        {
        //            jsonResp.Success = httpResponse.StatusCode.Equals(HttpStatusCode.OK);
        //        }
        //        else
        //        {
        //            jsonResp = new ResponseCambioDatiPEC() 
        //            {
        //                Success = false
        //            };
        //        }

        //        return jsonResp;
        //    }
        //}

        private string CombinePath(string methodPath)
        {
            var baseUrl = new UriBuilder(_apiUrlBase);
            baseUrl.Path += methodPath;

            return baseUrl.ToString().Replace(":443", "");
        }

    }
}

