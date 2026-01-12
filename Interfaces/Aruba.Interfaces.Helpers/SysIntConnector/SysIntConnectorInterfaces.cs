using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Aruba.ServiceReferences;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Newtonsoft.Json;

namespace Aruba.Interfaces.Helpers.SysIntConnector
{
    public class SysIntConnectorInterfaces
    {
        private string _apiUrlBase;
        private string _accessToken;

        public SysIntConnectorInterfaces(string apiUrlBase, string accessToken)
        {
            _apiUrlBase = apiUrlBase;
            _accessToken = accessToken;
            ServiceManager.SetApplicationTls();
        }
        public ReadModel.CommercialContractSAPCallback_Response SendCallbackToSAP(DTO.CommercialContractFromSAP_Response parData)
        {
            var responseCallBack = new ReadModel.CommercialContractSAPCallback_Response();
            ReadModel.CommercialContractSAPCallback_Response.DedicatedServerContract_Response callBackResponse = null;
            string myProtocol = string.Empty;
            string defaultProtocol = string.Empty;
            try
            {
                string sendDedicatedServerContractUrl = CCSAPHelpers.CustomPath.Join(_apiUrlBase, "dedicatedservercontract", "result");

            using (var httpClient = new HttpClient())
            {
                using (var request = new HttpRequestMessage(new HttpMethod("POST"), sendDedicatedServerContractUrl))
                {


                   System.Net.ServicePoint mySP = System.Net.ServicePointManager.FindServicePoint(new Uri(sendDedicatedServerContractUrl));
                   myProtocol = mySP.ProtocolVersion.ToString();
                   defaultProtocol = System.Net.ServicePointManager.SecurityProtocol.ToString();

                        var json = JsonConvert.SerializeObject(parData);
                    var data = new StringContent(json, Encoding.UTF8, "application/json");
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);

                    var response = httpClient.PostAsync(sendDedicatedServerContractUrl, data).Result;

                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        responseCallBack.Success = true;
                    }
                    else
                    {
                        string responseResult = response.Content.ReadAsStringAsync().Result;
                        if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                            callBackResponse = CCSAPHelpers.DeserializeResultFromSap(responseResult);

                        if (callBackResponse != null)
                        {
                            responseCallBack.DedicatedServerResponse = callBackResponse;
                            responseCallBack.ResultMessage = String.Format("[Error]: {0}, [Detail]: {1}", MessageCodesCommercialContracts.ERR_COMMCONTRACTS_GET_COMMCONTRACTSAP_INVIOESITOLOG.Message, JsonSerializer.ObjectToString(callBackResponse));

                        }
                        else
                        {
                            responseCallBack.ResultMessage = String.Format("{0}: {1} - {2}", MessageCodesCommercialContracts.ERR_COMMCONTRACTS_GET_COMMCONTRACTSAP_INVIOESITOLOG.Message, response.StatusCode.ToString(), responseResult);
                        }

                        responseCallBack.Success = false;
                        responseCallBack.ResultCode = MessageCodesCommercialContracts.ERR_COMMCONTRACTS_GET_COMMCONTRACTSAP_INVIOESITOLOG.ToString();

                    }


                }
            }
            }
            catch (Exception ex)
            {
                responseCallBack.Success = false;
                responseCallBack.ResultCode = MessageCodesCommercialContracts.ERR_COMMCONTRACTS_GET_COMMCONTRACTSAP_INVIOESITOLOG.ToString();
                responseCallBack.ResultMessage = String.Format("{0}: {1} - {2} - ProtocolVersion({3})-default({4})", MessageCodesCommercialContracts.ERR_COMMCONTRACTS_GET_COMMCONTRACTSAP_INVIOESITOLOG.Message, ex.InnerException, ex.StackTrace, myProtocol, defaultProtocol);
            }
           
            return responseCallBack;
            
        }


     
     
    }
}
