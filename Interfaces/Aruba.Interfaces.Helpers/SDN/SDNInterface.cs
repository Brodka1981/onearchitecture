using Aruba.Business.DTO;
using Aruba.Business.ReadModel.Enums;
using Aruba.Business.ReadModel.SDN;
using Aruba.Interfaces.Helpers.KeyCloak;
using Aruba.Interfaces.Helpers.SDN.Models;
using Aruba.ServiceReferences;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using ReqModels = Aruba.Interfaces.Helpers.SDN.Models.InternalModels.Requests;


namespace Aruba.Interfaces.Helpers.SDN
{
    public class SDNInterface// : ISDNInterface
    {
        //SDNTokenGenerator _stg;
        private string _apiUrlBase;
        private string _accessToken;
        private string _referrerContext;
        private const string HEADER_X_USER = "X-User";
        private const string HEADER_X_REFERRER_CONTEXT = "X-ReferrerContext";
        private const string HEADER_AUTH_BEARER = "Bearer";
        private const string SDN_PATH_VIRTUALNETWORKS = "api/v1/virtualnetworks";
        private const string SDN_HTTP_CONTENT = "application/json";

        public SDNInterface(string apiUrlBase, string accessToken, string referredContext)
        {
            _apiUrlBase = apiUrlBase;
            _accessToken = accessToken;
            _referrerContext = referredContext;
            

            ServiceManager.SetApplicationTls();
        }

        #region VIRTUAL NETWORK - SWAAS

        public List<SDNVirtualNetworkResponse> GetVirtualNetworks(string swaasUsername)
        {
            var virtualNetworksResponse = new List<SDNVirtualNetworkResponse>();
            var url = Path.Combine(_apiUrlBase, SDN_PATH_VIRTUALNETWORKS);
            using (var httpClient = GetSDNHttpClient(swaasUsername))
            {
                using (var request = new HttpRequestMessage(new HttpMethod("GET"), url))
                {
                    var response = httpClient.GetAsync(url).Result;
                    string respContext = response.Content.ReadAsStringAsync().Result;
                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        virtualNetworksResponse = JsonConvert.DeserializeObject<List<SDNVirtualNetworkResponse>>(respContext);
                        return virtualNetworksResponse;
                    }
                    else
                    {
                        throw new Exception($"statusCode {response.StatusCode}, msg:{respContext}");
                    }

                }
            }
        }

        public SDNVirtualNetworkDetailsResponse GetVirtualNetwork(string IdVirtualNetwork, string swaasUsername)
        {
            var url = Path.Combine(_apiUrlBase, SDN_PATH_VIRTUALNETWORKS, IdVirtualNetwork.ToString());
            using (var httpClient = GetSDNHttpClient(swaasUsername))
            {
                using (var request = new HttpRequestMessage(new HttpMethod("GET"), url))
                {
                    var response = httpClient.GetAsync(url).Result;
                    string respContext = response.Content.ReadAsStringAsync().Result;
                    
                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        var virtualNetworksResponse = JsonConvert.DeserializeObject<SDNVirtualNetworkDetailsResponse>(response.Content.ReadAsStringAsync().Result);
                        return virtualNetworksResponse;
                    }
                    else
                    {
                        throw new Exception($"statusCode {response.StatusCode}, msg:{respContext}");
                    }
                }
            }
        }

        public SDNResponse PostVirtualNetwork(string friendlyName, string region, string callBackUrl, string swaasUsername)
        {
            var result = new SDNResponse() { OperationId = new SDNOperationResult(), Error = new SDNError() };

            var url = Path.Combine(_apiUrlBase, SDN_PATH_VIRTUALNETWORKS);
            using (var httpClient = GetSDNHttpClient(swaasUsername))
            {
                using (var request = new HttpRequestMessage(new HttpMethod("POST"), url))
                {
                    var sdnVirtualNetwork = new ReqModels.SDNVirtualNetwork(friendlyName, region, callBackUrl);

                    var json = JsonConvert.SerializeObject(sdnVirtualNetwork);
                    var data = new StringContent(json, Encoding.UTF8, SDN_HTTP_CONTENT);

                    var response = httpClient.PostAsync(url, data).Result;
                    var virtualNetworksResponse = response.Content.ReadAsStringAsync().Result;
                    string respContext = response.Content.ReadAsStringAsync().Result;

                    if (virtualNetworksResponse != null)
                    {
                        var opId = JsonConvert.DeserializeObject<SDNOperationResult>(virtualNetworksResponse);
                        result.OperationId = opId;
                        var err = JsonConvert.DeserializeObject<SDNError>(virtualNetworksResponse);
                        result.Error = err;
                        if (string.IsNullOrEmpty(opId.OperationId))
                        {
                            throw new Exception($"statusCode {response.StatusCode}, msg:{respContext}");
                        }

                        return result;
                    }
                }
            }
            return null;
        }

        public SDNResponse PutVirtualNetworkFriendlyName(string friendlyName, string virtualNetworkId, string swaasUsername)
        {
            var result = new SDNResponse() { OperationId = new SDNOperationResult(), Error = new SDNError() };

            var url = Path.Combine(_apiUrlBase, SDN_PATH_VIRTUALNETWORKS, virtualNetworkId, "friendlyname");

            using (var httpClient = GetSDNHttpClient(swaasUsername))
            {
                using (var httpRequest = new HttpRequestMessage(new HttpMethod("PUT"), url))
                {
                    var sdnFriendlyName = new ReqModels.SDNFriendlyName(friendlyName);

                    var json = JsonConvert.SerializeObject(sdnFriendlyName);
                    var data = new StringContent(json, Encoding.UTF8, SDN_HTTP_CONTENT);

                    var response = httpClient.PutAsync(url, data).Result;

                    var virtualNetworksResponse = response.Content.ReadAsStringAsync().Result;
                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        result.OperationId = new SDNOperationResult() {  OperationId="0"};
                        result.Error = new SDNError();
                        return result;
                    }
                    else
                    {
                        result.OperationId = new SDNOperationResult() { OperationId=string.Empty};
                        result.Error = JsonConvert.DeserializeObject<SDNError>(virtualNetworksResponse);
                        return result;
                    }
                }
            }
        }

        public SDNResponse DeleteVirtualNetwork(string virtualNetworkId, string swaasUsername)
        {
            var result = new SDNResponse() { OperationId = new SDNOperationResult(), Error = new SDNError() };

            var url = Path.Combine(_apiUrlBase, SDN_PATH_VIRTUALNETWORKS, virtualNetworkId);
            using (var httpClient = GetSDNHttpClient(swaasUsername))
            {

                using (var request = new HttpRequestMessage(new HttpMethod("DELETE"), url))
                {
                    //var request = new HttpRequestMessage(HttpMethod.Delete, url);
                    var deleteWaasVirtualNetwork = new ReqModels.SDNDeleteVirtualNetwork()
                    {
                        CallbackUrl = null
                    };
                    //var json = JsonConvert.SerializeObject(deleteWaasVirtualNetwork);
                    //var data = new StringContent(json, Encoding.UTF8, SDN_HTTP_CONTENT);
                    request.Content = new StringContent(JsonConvert.SerializeObject(deleteWaasVirtualNetwork), Encoding.UTF8, SDN_HTTP_CONTENT);

                    var response = httpClient.SendAsync(request).Result;

                    var virtualNetworksResponse = response.Content.ReadAsStringAsync().Result;
                    if (virtualNetworksResponse != null)
                    {
                        var opId = JsonConvert.DeserializeObject<SDNOperationResult>(virtualNetworksResponse);
                        result.OperationId = opId;
                        var err = JsonConvert.DeserializeObject<SDNError>(virtualNetworksResponse);
                        result.Error = err;

                        return result;
                    }
                }
            }
            return null;
        }

        public SDNResponse SetStatusVirtualNetwork(string virtualNetworkId, string swaasUsername, Models.Enums.SDNVirtualNetworkStatus status)
        {
            var result = new SDNResponse() { OperationId = new SDNOperationResult(), Error = new SDNError() };

            var url = Path.Combine(_apiUrlBase, SDN_PATH_VIRTUALNETWORKS, virtualNetworkId, "status");
            using (var httpClient = GetSDNHttpClient(swaasUsername))
            {

                using (var request = new HttpRequestMessage(new HttpMethod("PUT"), url)) {
                    
                    var reactivateWaasVirtualNetwork = new ReqModels.SDNSetNetworkStatsus() {
                        Status = status.ToString().ToLower(),
                        CallbackUrl = null
                    };

                    request.Content = new StringContent(JsonConvert.SerializeObject(reactivateWaasVirtualNetwork), Encoding.UTF8, SDN_HTTP_CONTENT);

                    var response = httpClient.SendAsync(request).Result;

                    var virtualNetworksResponse = response.Content.ReadAsStringAsync().Result;
                    if (virtualNetworksResponse != null) 
                    {
                        var opId = JsonConvert.DeserializeObject<SDNOperationResult>(virtualNetworksResponse);
                        result.OperationId = opId;
                        var err = JsonConvert.DeserializeObject<SDNError>(virtualNetworksResponse);
                        result.Error = err;

                        return result;
                    }
                }
            }
            return null;
        }
        
        #endregion

        #region RESOURCES - COLLEGAMENTI

        public SDNResponse PostVirtualNetworkResource(string virtualNetworkId, string swaasUsername, string pod, string resuourceName, string resourceType, SDNSWAASSwitchInfo switchInfo)
        {
            var result = new SDNResponse() { OperationId = new SDNOperationResult(), Error = new SDNError() };

            var url = Path.Combine(_apiUrlBase, SDN_PATH_VIRTUALNETWORKS, virtualNetworkId, "resources");
            using (var httpClient = GetSDNHttpClient(swaasUsername))
            {
                using (var request = new HttpRequestMessage(new HttpMethod("POST"), url))
                {
                    var sdnSwitchInfo = new Models.SDNSWAASSwitchInfo(switchInfo.SwitchIP, switchInfo.SwitchName, switchInfo.SwitchPort, switchInfo.VirtualSwitchName, switchInfo.ServiceName);

                    var _model = new ReqModels.SDNVirtualNetworkResource()
                    {
                        CallbackUrl = null,
                        ResourceName = resuourceName,
                        ResourcePod = pod,
                        ResourceType = resourceType,
                        Options = sdnSwitchInfo
                    };

                    var json = JsonConvert.SerializeObject(_model);
                    var data = new StringContent(json, Encoding.UTF8, SDN_HTTP_CONTENT);
                    
                    var response = httpClient.PostAsync(url, data).Result;
                    var virtualNetworksResponse = response.Content.ReadAsStringAsync().Result;

                    if (virtualNetworksResponse != null)
                    {
                        var opId = JsonConvert.DeserializeObject<SDNOperationResult>(virtualNetworksResponse);
                        result.OperationId = opId;
                        var err = JsonConvert.DeserializeObject<SDNError>(virtualNetworksResponse);
                        result.Error = err;

                        return result;
                    }
                }
            }
            return null;
        }

        public SDNResponse DeleteVirtualNetworkResource(string swaasUsername, string idVirtualNetwork, string idResource, SDNSWAASSwitchInfo switchInfo)
        {
            var result = new SDNResponse() { OperationId = new SDNOperationResult(), Error = new SDNError() };

            var url = Path.Combine(_apiUrlBase, SDN_PATH_VIRTUALNETWORKS, idVirtualNetwork, "resources", idResource);
            using (var httpClient = GetSDNHttpClient(swaasUsername))
            {

                using (var request = new HttpRequestMessage(new HttpMethod("DELETE"), url))
                {
 
                    var deleteWaasVirtualNetwork = new ReqModels.SDNDeleteResource()
                    {
                        CallbackUrl = null,
                        Options = switchInfo
                    };

                    request.Content = new StringContent(JsonConvert.SerializeObject(deleteWaasVirtualNetwork), Encoding.UTF8, SDN_HTTP_CONTENT);

                    var response = httpClient.SendAsync(request).Result;

                    var virtualNetworksResponse = response.Content.ReadAsStringAsync().Result;
                    if (virtualNetworksResponse != null)
                    {
                        var opId = JsonConvert.DeserializeObject<SDNOperationResult>(virtualNetworksResponse);
                        result.OperationId = opId;
                        var err = JsonConvert.DeserializeObject<SDNError>(virtualNetworksResponse);
                        result.Error = err;

                        return result;
                    }
                }
            }
            return null;
        }

        #endregion

        private HttpClient GetSDNHttpClient(string swaasUsername)
        {
            var httpClient = new HttpClient();

            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(HEADER_AUTH_BEARER, _accessToken);
            httpClient.DefaultRequestHeaders.Add(HEADER_X_USER, swaasUsername);
            httpClient.DefaultRequestHeaders.Add(HEADER_X_REFERRER_CONTEXT, _referrerContext);

            return httpClient;
        }

    }

    //public interface ISDNInterface
    //{
    //    List<SDNVirtualNetworkResponse> GetVirtualNetworks(string swaasUsername);
    //    SDNVirtualNetworkDetailsResponse GetVirtualNetwork(string IdVirtualNetwork, string swaasUsername);
    //    SDNResponse PostVirtualNetwork(string friendlyName, string region, string callBackUrl, string swaasUsername);
    //    SDNResponse PutVirtualNetworkFriendlyName(string friendlyName, string virtualNetworkId, string swaasUsername);
    //    SDNResponse DeleteVirtualNetwork(string swaasUsername, string idVirtualNetwork);
    //    SDNResponse SetStatusVirtualNetwork(string virtualNetworkId, string swaasUsername, Models.Enums.SDNVirtualNetworkStatus status);
    //    SDNResponse PostVirtualNetworkResource(string virtualNetworkId, string swaasUsername, string pod, string resuourceName, string resourceType, SDNSWAASSwitchInfo switchInfo);
    //    SDNResponse DeleteVirtualNetworkResource(string swaasUsername, string idVirtualNetwork, string idResource);
    //}

    public class SDNWithKeyClockInterfaceReadModel : SDNTokenGenerator
    {

        private string _keyCloakApiUrlBase = string.Empty;
        private string _keyCloakClientId = string.Empty;
        private string _KeyCloakClientSecret = string.Empty;

        public string GetToken()
        {
            //return GetKeyKloakAccessToken("", "", "");
            var access_token = GetKeyKloakAccessToken(_keyCloakApiUrlBase, _keyCloakClientId, _KeyCloakClientSecret);

            if (string.IsNullOrEmpty(access_token))
            {
                throw new Exception("keycloak fails getting token");
            }
            return access_token;
        }

        public SDNWithKeyClockInterfaceReadModel(string keyCloakApiUrlBase, string keyCloakClientId, string KeyCloakClientSecret)
        {
            _keyCloakApiUrlBase = keyCloakApiUrlBase;
            _keyCloakClientId = keyCloakClientId;
            _KeyCloakClientSecret = KeyCloakClientSecret;
        }

        private string GetKeyKloakAccessToken(string keyCloakApiUrlBase, string keyCloakClientId, string keyCloakClientSecret)
        {
            var keykloakInterface = new KeyCloakInterface(keyCloakApiUrlBase, keyCloakClientId, keyCloakClientSecret);
            return keykloakInterface.GetAccessToken();
        }
    }

    public interface SDNTokenGenerator
    {
        string GetToken();
    }

}