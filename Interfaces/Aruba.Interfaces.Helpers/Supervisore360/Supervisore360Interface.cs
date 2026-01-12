using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.ServiceReferences;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.ReadModel.Supervisore360;
using System.Security.Policy;
using Aruba.Business.DTO.Supervisore360;

namespace Aruba.Interfaces.Helpers
{
    public class Supervisore360Interface
    {
        private string _apiUrlBase;
        private string _accessToken;

        public Supervisore360Interface(string apiUrlBase, string accessToken)
        {
            _apiUrlBase = apiUrlBase;
            _accessToken = accessToken;
            ServiceManager.SetApplicationTls();
        }

        public SupervisoreSetContactResponse SetContact(Supervisore360SetContactRequest value)
        {
            var setContactUrl = CombinePath("/contacts");
            using (var httpClient = new HttpClient())
            {
                var json = JsonConvert.SerializeObject(value);
                var data = new StringContent(json, Encoding.UTF8, "application/json");
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
                var response = httpClient.PutAsync(setContactUrl, data).Result;
                var _supervisoreSetContactResponse = JsonConvert.DeserializeObject<SupervisoreSetContactResponse>(response.Content.ReadAsStringAsync().Result);
                if (_supervisoreSetContactResponse != null)
                {
                    return _supervisoreSetContactResponse;
                }
            }
            return null;
        }

        public SupervisoreGetContactDetail GetContact(string username)
        {
            var getContactUrl = CombinePath("/supervisor/datainfo");


            using (var httpClient = new HttpClient())
            {
                dynamic bodyPars = new System.Dynamic.ExpandoObject();
                bodyPars.username = username;

                var json = JsonConvert.SerializeObject(bodyPars);

                var data = new StringContent(json, Encoding.UTF8, "application/json");
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
                var response = httpClient.PostAsync(getContactUrl, data).Result;
                var supervisoreSetContactResponse = JsonConvert.DeserializeObject<SupervisoreSetContactResponse>(response.Content.ReadAsStringAsync().Result);
                if (supervisoreSetContactResponse != null && supervisoreSetContactResponse.data != null)
                {
                    var supervisoreGetResponse = GetContact(supervisoreSetContactResponse.data.id);
                    if (supervisoreGetResponse != null)
                        return new SupervisoreGetContactDetail
                        {
                            userId = supervisoreGetResponse.userId,
                            email = supervisoreGetResponse.email,
                            mobile = supervisoreGetResponse.mobile
                        };

                }
            }

            return null;

        }

        private SupervisoreGetContactDetail GetContact(int userId)
        {
            var methodPath = "/contacts/" + userId.ToString();
            var getContactUrl = CombinePath(methodPath);

            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
                var response = httpClient.GetAsync(getContactUrl).Result;
                var supervisoreSetContactResponse = JsonConvert.DeserializeObject<SupervisoreSetContactResponse>(response.Content.ReadAsStringAsync().Result);
                if (supervisoreSetContactResponse != null && supervisoreSetContactResponse.data != null)
                    return new SupervisoreGetContactDetail
                    {
                        userId = supervisoreSetContactResponse.data.userId,
                        email = supervisoreSetContactResponse.data.email,
                        mobile = supervisoreSetContactResponse.data.mobileNumber
                    };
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
