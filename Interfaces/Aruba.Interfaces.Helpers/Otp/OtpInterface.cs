using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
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
    public class OtpInterface
    {
        private string _apiUrlBase;
        private string _accessToken;
        private string _appId;
        private string _operationType;        

        public OtpInterface(string apiUrlBase, string accessToken, string appId, string operationType)
        {
            _apiUrlBase = apiUrlBase;
            _accessToken = accessToken;
            _appId = appId;
            _operationType = operationType;
            ServiceManager.SetApplicationTls();
        }

       
        public SendOtpResponse SendOtp(SendOtpRequest par)
        {
            if (string.IsNullOrWhiteSpace(par.Username))
            {
                throw new Exception(string.Format("Error in SendOTP: Null Username"));
            }
            
            var sendOtpUrl = Path.Combine(_apiUrlBase, "authorize");
            using (var httpClient = new HttpClient())
            {
                using (var request = new HttpRequestMessage(new HttpMethod("POST"), sendOtpUrl))
                {
                    var parInternal = new SendOtpRequestInternal()
                    {
                        appId = _appId,
                        channel = par.ChannelType == OtpChannelType.Email ? "EMAIL" : "SMS",
                        channelInfo = par.Channel,
                        operationType = _operationType,
                        userId = par.Username
                    };

                    var json = JsonConvert.SerializeObject(parInternal);
                    var data = new StringContent(json, Encoding.UTF8, "application/json");
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
                    var response = httpClient.PostAsync(sendOtpUrl, data).Result;
                    var stringResponse = response.Content.ReadAsStringAsync().Result;
                    var sendOtpResponseInternal = JsonConvert.DeserializeObject<SendOtpResponseInternal>(stringResponse);

                    if(sendOtpResponseInternal == null)
                    {
                        throw new Exception(string.Format("Error in SendOTP: Null Response"));
                    }

                    if (response.IsSuccessStatusCode && !string.IsNullOrWhiteSpace(sendOtpResponseInternal.authRequestId))
                    {                                                
                        return new SendOtpResponse()
                        {
                            AuthRequestId = sendOtpResponseInternal.authRequestId,
                            ExpireIn = sendOtpResponseInternal.expireIn,
                            Interval = sendOtpResponseInternal.interval
                        };                        
                    }
                    else
                    {
                        throw new Exception(string.Format("Error in SendOTP: {0}", stringResponse));
                    }
                }
            }            
        }

        public CheckOtpResponse CheckOtp(CheckOtpRequest par)
        {
            if (string.IsNullOrWhiteSpace(par.Username))
            {
                throw new Exception(string.Format("Error in CheckOtp: Null Username"));
            }
            
            var checkOtpUrl = string.Format("{0}/authorize/{1}", _apiUrlBase, par.AuthRequestId);
            using (var httpClient = new HttpClient())
            {
                using (var request = new HttpRequestMessage(new HttpMethod("PUT"), checkOtpUrl))
                {
                    var parInternal = new CheckOtpRequestInternal()
                    {
                        verificationCode = par.VerificationCode,
                        consumed = true,                                                
                        operationType = _operationType,
                        userId = par.Username
                    };

                    var json = JsonConvert.SerializeObject(parInternal);
                    var data = new StringContent(json, Encoding.UTF8, "application/json");
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
                    var response = httpClient.PutAsync(checkOtpUrl, data).Result;
                    var stringResponse = response.Content.ReadAsStringAsync().Result;
                    var checkOtpResponseInternal = JsonConvert.DeserializeObject<CheckOtpResponseInternal>(stringResponse);
                    
                    if (checkOtpResponseInternal == null)
                    {
                        throw new Exception(string.Format("Error in CheckOtp: Null Response"));
                    }

                    if (response.IsSuccessStatusCode)
                    {                                                
                        if (checkOtpResponseInternal != null)
                        {
                            return new CheckOtpResponse()
                            {
                                IsValid = checkOtpResponseInternal.success
                            };
                        }
                    }
                    else
                    {
                        throw new Exception(string.Format("Error in CheckOtp: {0}", stringResponse));
                    }
                }
            }
            return null;
        }
    }
}
