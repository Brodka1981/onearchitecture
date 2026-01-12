
using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.SDN;
using Aruba.ServiceReferences;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers
{
    public class PECCoreInterface
    {
        private string _apiUrlBase;
        private string _accessToken;

        public PECCoreInterface(string apiUrlBase, string accessToken)
        {
            _apiUrlBase = apiUrlBase;
            _accessToken = accessToken;
            ServiceManager.SetApplicationTls();
        }

        public PECCoreSetContactResponse SetContact(PECCoreSetContactRequest value)
        {
            
            var setContactUrl = CombinePath("/contact/post");
            using (var httpClient = new HttpClient())
            {
                using (var request = new HttpRequestMessage(new HttpMethod("POST"), setContactUrl))
                {                    
                    var json = JsonConvert.SerializeObject(value);
                    var data = new StringContent(json, Encoding.UTF8, "application/json");
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
                    var response = httpClient.PostAsync(setContactUrl, data).Result;
                    var PECCoreSetContactResponse = JsonConvert.DeserializeObject<PECCoreSetContactResponse>(response.Content.ReadAsStringAsync().Result);
                    if (PECCoreSetContactResponse != null)
                    {
                        return PECCoreSetContactResponse;
                    }
                }
            }
            return null;
        }

        public PECCoreSetContactResponse GetContact(string username)
        {
            var getContactUrl = CombinePath("/contact/get");
            
            using (var httpClient = new HttpClient())
            {
                using (var request = new HttpRequestMessage(new HttpMethod("POST"), getContactUrl))
                {
                    dynamic bodyPars = new System.Dynamic.ExpandoObject();
                    bodyPars.username = username;

                    var json = JsonConvert.SerializeObject(bodyPars);

                    var data = new StringContent(json, Encoding.UTF8, "application/json");
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
                    var response = httpClient.PostAsync(getContactUrl, data).Result;
                    var PECCoreSetContactResponse = JsonConvert.DeserializeObject<PECCoreSetContactResponse>(response.Content.ReadAsStringAsync().Result);
                    if (PECCoreSetContactResponse != null)
                    {
                        return PECCoreSetContactResponse;
                    }
                }
            }

            return null;
        }


        public PECOTPResponse AssocOTP(PecOTPDisplayAssoc value)
        {

            var assocOTPUrl = CombinePath("/contact/2fa");
            using (var httpClient = new HttpClient())
            {
                using (var request = new HttpRequestMessage(new HttpMethod("POST"), assocOTPUrl))
                {
                    var json = JsonConvert.SerializeObject(value);
                    var data = new StringContent(json, Encoding.UTF8, "application/json");
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
                    var response = httpClient.PostAsync(assocOTPUrl, data).Result;
                    var PECAssocOTPResponse = JsonConvert.DeserializeObject<PECOTPResponse>(response.Content.ReadAsStringAsync().Result);
                    if (PECAssocOTPResponse != null)
                    {
                        return PECAssocOTPResponse;
                    }
                }
            }
            return null;
        }

        public PECOTPResponse GetOTPInfo(OTPUsernameResponse value)
        {
            var getOtpUrl = CombinePath("/contact/get");

            using (var httpClient = new HttpClient())
            {
                using (var request = new HttpRequestMessage(new HttpMethod("POST"), getOtpUrl))
                {
                    var json = JsonConvert.SerializeObject(value);
                    var data = new StringContent(json, Encoding.UTF8, "application/json");
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
                    var response = httpClient.PostAsync(getOtpUrl, data).Result;
                    var PECOTPResponse = JsonConvert.DeserializeObject<PECOTPResponse>(response.Content.ReadAsStringAsync().Result);
                    if (PECOTPResponse != null)
                    {
                        return PECOTPResponse;
                    }
                }
            }
            return null;
        }

        private string CombinePath(string methodPath)
        {
            var getContactUrl = new UriBuilder(_apiUrlBase);
            getContactUrl.Path += methodPath;

            return getContactUrl.ToString().Replace(":443", "");
        }

    }
}
