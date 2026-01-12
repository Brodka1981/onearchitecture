using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper.CDN_Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper
{
    class HostingCDN_ServiceWrapper
    {
        private string BaseRequestUrl => ConfigurationManager.AppSettings["HostingCDN_ServiceSSL_Url"].Trim('/');
        
        public HostingCDN_ServiceWrapper() { }

        public bool Exists(string cdn_id_or_name)
        {
            return !String.IsNullOrEmpty(GetCDN(cdn_id_or_name, false)?.name);
        }

        /// <summary>
        /// Get CDN
        /// </summary>
        /// <param name="cdn_id_or_name"></param>
        public CDN_Hosting GetCDN(string cdn_id_or_name, bool throwError = true)
        {
            // POST
            var response = "";
            cdn_id_or_name = cdn_id_or_name.StartsWith("www.") ? cdn_id_or_name.Substring(4) : cdn_id_or_name;
            var apiLink = GetApiLink("HostingCDN_ServiceSSL_Api_GetCDN").Replace("{cdn_id_or_name}", cdn_id_or_name);

            try
            {
                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", GetCDNToken());
                    var resp = client.GetAsync(apiLink).GetAwaiter().GetResult();
                    response = resp.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                    return JsonConvert.DeserializeObject<CDN_Hosting>(response);
                }
            }
            catch (Exception ex)
            {
                if (throwError)
                    throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_MAKE_SSL_CERTIFICATE_PROVISION_FAILED,
                        $"HostingCDN_ServiceWrapper ----> GetCDN() error for {cdn_id_or_name}  URL: - {apiLink} Response: - {response} EX: - {ex.Message}");
                else
                    return null;
            }
        }

        /* {
              "pkey": "-----BEGIN PRIVATE KEY-----\n...\n-----END PRIVATE KEY-----",
              "cert": "-----BEGIN CERTIFICATE-----\n...\n-----END CERTIFICATE-----",
              "intermediate": "-----BEGIN CERTIFICATE-----\n...\n-----END CERTIFICATE-----",
              "key": "password"
            }
        */
        /// <summary>
        /// Install SSL on CDN
        /// </summary>
        /// <param name="cdn_id_or_name"></param>
        /// <param name="pkey"></param>
        /// <param name="cert"></param>
        /// <param name="pass"></param>
        /// <param name="certIntermidiate"></param>
        public bool InstallSSL(string cdn_id_or_name, string pkey, string cert, string password, string certIntermidiate = null)
        {
            return InstallUpdateSSL(cdn_id_or_name, pkey, cert, password, certIntermidiate, true);
        }

        /// <summary>
        /// Update SSL
        /// </summary>
        /// <param name="cdn_id_or_name"></param>
        /// <param name="pkey"></param>
        /// <param name="cert"></param>
        /// <param name="pass"></param>
        /// <param name="certIntermidiate"></param>
        public bool UpdateSSL(string cdn_id_or_name, string pkey, string cert, string password, string certIntermidiate = null)
        {
            return InstallUpdateSSL(cdn_id_or_name, pkey, cert, password, certIntermidiate);
        }

        private bool InstallUpdateSSL(string cdn_id_or_name, string pkey, string cert, string password, string certIntermidiate = null, bool install = false)
        {
            var response = "";
            cdn_id_or_name = cdn_id_or_name.StartsWith("www.") ? cdn_id_or_name.Substring(4) : cdn_id_or_name;
            var apiLink = GetApiLink("HostingCDN_ServiceSSL_Api_Ssl").Replace("{cdn_id_or_name}", cdn_id_or_name);
            var json = "{ \"pkey\":\"" + pkey.Replace("\r\n", "\\n").Replace("\n", "\\n") + "\"," +
            "\r\n \"cert\":\"" + cert.Replace("\r\n", "\\n").Replace("\n", "\\n") + "\"," +
            ((string.IsNullOrEmpty(certIntermidiate)) ? "" : "\r\n\"intermediate\":\"" + certIntermidiate.Replace("\r\n", "\\n").Replace("\n", "\\n") + "\",") +
            "\r\n\"key\":\"" + password.Replace("\r\n", "").Replace("\n", "") + "\"}";
            try
            {
                var httpContent = new StringContent(json, Encoding.UTF8, "application/json");
                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", GetCDNToken());
                    var content = install ? client.PostAsync(apiLink, httpContent).GetAwaiter().GetResult() : client.PutAsync(apiLink, httpContent).GetAwaiter().GetResult();
                    response = content.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                    if (((int)content.StatusCode >= 200 && (int)content.StatusCode < 300) || JsonConvert.DeserializeObject<CDN_Hosting>(response).ssl_enabled)
                        return true;
                    else
                    {
                        var addInfo = $"pkey:{string.IsNullOrEmpty(pkey).ToString()} cert:{string.IsNullOrEmpty(cert).ToString()} intermediate cert:{string.IsNullOrEmpty(certIntermidiate).ToString()}";
                        throw new Exception($"HostingCDN_ServiceWrapper ----> InstallUpdateSSL() cdn_id:{cdn_id_or_name} Request:{addInfo} Response:{response}");
                    }
                }
            }
            catch (Exception ex)
            {
                var addInfo = $"pkey:{string.IsNullOrEmpty(pkey).ToString()} cert:{string.IsNullOrEmpty(cert).ToString()} intermediate cert:{string.IsNullOrEmpty(certIntermidiate).ToString()}";
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_MAKE_SSL_CERTIFICATE_PROVISION_FAILED,
                    $"HostingCDN_ServiceWrapper ----> InstallUpdateSSL() error for {cdn_id_or_name} Install: - {install.ToString()}  URL: - {apiLink} Request - {addInfo} Response: - {response} EX: - {ex.Message}");
            }
        }

        /// <summary>
        /// Removing SSL 
        /// </summary>
        /// <param name="cdn_id_or_name"></param>
        /// <param name="certIntermidiate"></param>
        public bool DeleteSSL(string cdn_id_or_name)
        {
            // DELETE
            cdn_id_or_name = cdn_id_or_name.StartsWith("www.") ? cdn_id_or_name.Substring(4) : cdn_id_or_name;
            var apiLink = GetApiLink("HostingCDN_ServiceSSL_Api_Ssl").Replace("{cdn_id_or_name}", cdn_id_or_name);
            var token = GetCDNToken();
            var response = "";
            try
            {
                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    var resp = client.DeleteAsync(apiLink).GetAwaiter().GetResult();
                    response = resp.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                    if (resp.StatusCode == HttpStatusCode.OK)
                        return true;
                    throw new Exception($"HostingCDN_ServiceWrapper ----> DeleteSSL() cdn_id:{cdn_id_or_name} Url:{apiLink} Response:{response}");
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_MAKE_SSL_CERTIFICATE_PROVISION_FAILED,
                    $"HostingCDN_ServiceWrapper ----> DeleteSSL() cdn_id:{cdn_id_or_name}  URL: - {apiLink} Response: - {response} EX: - {ex.Message}");
            }
        }

        private string GetApiLink(string appSettingsName) =>  $"{BaseRequestUrl}/{ConfigurationManager.AppSettings[appSettingsName].TrimStart('/')}";
        
        private string GetCDNToken()
        {
            try
            {
                var client_id = ConfigurationManager.AppSettings["HostingCDN_ClientId"];
                var client_secret = ConfigurationManager.AppSettings["HostingCDN_ClientSecret"];
                var grand_type = ConfigurationManager.AppSettings["HostingCDN_GrandType"];
                var url = ConfigurationManager.AppSettings["HostingCDN_Login2Api"];

                using (var client = new HttpClient())
                {
                    var dic = new Dictionary<string, string>
                {
                    { "client_id", client_id },
                    { "grant_type", grand_type },
                    { "client_secret", client_secret }
                };
                    using (var data = new FormUrlEncodedContent(dic))
                    {
                        var resp = client.PostAsync(url, data).GetAwaiter().GetResult();
                        var content = resp.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                        var token = JsonConvert.DeserializeObject<CDN_Token>(content);
                        return token.access_token;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"HostingCDN_ServiceWrapper ---> GetCDNToken() error: {ex.Message}", ex);
            }
        }  
    }
}