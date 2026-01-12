using Aruba.MessageBrokerSystem.Entities;
using Aruba.Technorail.DAL;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper
{   
    public class Epages_Provisioning_ServiceWrapper
    {        
        public Epages_Provisioning_ServiceWrapper()
        {
            ProvisionedItems = new List<string>();
            UnprovisionedItems = new List<string>();
        }

        public List<string> ProvisionedItems;
        public List<string> UnprovisionedItems;
        private string BaseRequestUrl
        {
            get { return ConfigurationManager.AppSettings["SslCertificate_Hosting_Epages_Provisioning_Url"]; }
        }

        private HttpClient Create_HttpClient()
        {
            var webRequestHandler = new WebRequestHandler();
            webRequestHandler.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) =>
            {
                return true;
            };

            var httpClient = new HttpClient(webRequestHandler);
            httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.ASCII.GetBytes(
                    ConfigurationManager.AppSettings["SslCertificate_Hosting_Epages_Provisioning_Username"] + ":" +
                        ConfigurationManager.AppSettings["SslCertificate_Hosting_Epages_Provisioning_Password"])));

            httpClient.Timeout = TimeSpan.FromSeconds(150);
            return httpClient;
        }

        private void Set_HasSSLCertificate(string domainName,bool value)
        {
            var client = new ServiceReferences.Provisioning.FrameworkProvisioningSoapClient();
            using (var context = new ArubaTechnorailDAL().ArubaTechnorailContext)
            {
                var adjustedDomain = Adjust_DomainName(domainName);
                var epagesDomains = context.USP_SSLGetEpagesDomains(adjustedDomain).ToList();
                var errorMessages = string.Empty;
                if (epagesDomains != null && epagesDomains.Count > 0)
                {                    
                    foreach(USP_SSLGetEpagesDomainsResult item in epagesDomains)
                    {
                        var wsResult = client.SetEpagesHasSsl(
                            new ServiceReferences.Provisioning.AuthSoapHd()
                            {
                                User = ConfigurationManager.AppSettings["SslCertificate_Hosting_Epages_Provisioning_Framework_User"],
                                Password = ConfigurationManager.AppSettings["SslCertificate_Hosting_Epages_Provisioning_Framework_Password"]
                            },
                            item.IdEpages.ToString(), value);

                        System.Threading.Thread.Sleep(2000); // wait 

                        if (!wsResult.Success)
                            errorMessages += string.Format("Error setting field HasSSLCertificate = {0} on domain {1} {2}",value.ToString(), item.dominio, wsResult.Message != null ? wsResult.Message : "No Error Message found") + Environment.NewLine;
                    }
                }
                else
                    throw new System.Net.WebException(string.Format("Error getting ExternalServiceID from USP_SSLGetEpagesDomains that match domain {0}", adjustedDomain));

                /*  Setting Has SSL on Epages */
                if (!string.IsNullOrEmpty(errorMessages))
                {
                    throw new System.Net.WebException(errorMessages);
                }
            }
        }

        public async Task<bool> IsCertInstalled(string domainName)
        {
            var adjustedDomain = Adjust_DomainName(domainName);
            var request = string.Format("{0}/{1}", this.BaseRequestUrl, adjustedDomain);
            var response = string.Empty;

            using (var httpClient = this.Create_HttpClient())
            {
                var httpResponse = await httpClient.GetAsync(request);
                if (httpResponse.Content != null)
                    response = await httpResponse.Content.ReadAsStringAsync();

                if (!httpResponse.IsSuccessStatusCode)
                    throw new System.Net.WebException(string.Format("StatusCode:{0}{3}ReasonPhrase:{1}{3}Headers:{2}{3}Domain:{4}{3}Body:{5}", httpResponse.StatusCode, httpResponse.ReasonPhrase, httpResponse.Headers, Environment.NewLine, adjustedDomain, response));                

                var deserializedResponse = JsonConvert.DeserializeObject<List<DomainStatus>>(response);
                if (deserializedResponse == null || deserializedResponse.Count == 0)
                    throw new ApplicationException("Cannot deserialize response");

                var result = await Task.FromResult(deserializedResponse[0]);
                return result.certificate_status;
            }
        }
        public async Task<bool> CheckStatusDomain_Async(string domainName,bool installed)
        {
            bool verified = true;
            var request = string.Empty;
            var response = string.Empty;
            try
            {
                using (var context = new ArubaTechnorailDAL().ArubaTechnorailContext)
                {
                    var adjustedDomain = Adjust_DomainName(domainName);
                    var epagesDomains = context.USP_SSLGetEpagesDomains(adjustedDomain).ToList();
                    var errorMessages = string.Empty;
                    if (epagesDomains != null && epagesDomains.Count > 0)
                    {
                        foreach (USP_SSLGetEpagesDomainsResult item in epagesDomains)
                        {
                            request = string.Format("{0}/{1}", this.BaseRequestUrl, Adjust_DomainName(item.dominio));
                            using (var httpClient = this.Create_HttpClient())
                            {
                                var httpResponse = await httpClient.GetAsync(request);
                                if (httpResponse.Content != null)
                                    response = await httpResponse.Content.ReadAsStringAsync();
                                if (!httpResponse.IsSuccessStatusCode)
                                    errorMessages += string.Format("StatusCode:{0}{3}ReasonPhrase:{1}{3}Headers:{2} Domain:{4}", httpResponse.StatusCode, httpResponse.ReasonPhrase, httpResponse.Headers, Environment.NewLine,item.dominio);

                                var deserializedResponse = JsonConvert.DeserializeObject<List<DomainStatus>>(response);
                                if (deserializedResponse == null || deserializedResponse.Count == 0)
                                    throw new ApplicationException("Cannot deserialize response");

                                var result = await Task.FromResult(deserializedResponse[0]);
                                if (!result.certificate_status == installed)
                                    verified = false;
                            }
                        }

                        if (!string.IsNullOrEmpty(errorMessages))
                            throw new System.Net.WebException(errorMessages);
                    }
                    return verified;
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_GETSTATUS_SSL_CERTIFICATE_EPAGES_FAILED
                    .AddPar(
                    string.Format("Domain:{0}", domainName),
                    string.Format("Request:{0}", request),
                    string.Format("Response:{0}", response)), ex);
            }

        }
        public async Task DeployDomain_Async(string domainName, string pem_Content, string pem_Password, string pem_PrivateKey)
        {
            var response = string.Empty;
            var adjustedDomain = Adjust_DomainName(domainName);
            var requestBody = Newtonsoft.Json.JsonConvert.SerializeObject(new
            {
                domain = adjustedDomain,
                key = pem_Password,
                pkey = pem_PrivateKey,
                cert = pem_Content
            });
            try
            {
                using (var context = new ArubaTechnorailDAL().ArubaTechnorailContext)
                {
                    var epagesDomains = context.USP_SSLGetEpagesDomains(adjustedDomain).ToList();
                    string errorMessages = string.Empty;
                    if (epagesDomains != null && epagesDomains.Count > 0)
                    {
                        foreach (USP_SSLGetEpagesDomainsResult item in epagesDomains)
                        {
                            requestBody = Newtonsoft.Json.JsonConvert.SerializeObject(new
                            {
                                domain = Adjust_DomainName(item.dominio),
                                key = pem_Password,
                                pkey = pem_PrivateKey,
                                cert = pem_Content
                            });

                            using (var httpClient = this.Create_HttpClient())
                            {
                                HttpResponseMessage httpResponse;
                                var isInstalled = await IsCertInstalled(item.dominio);
                                if (!isInstalled)
                                    httpResponse = await httpClient.PostAsync(this.BaseRequestUrl, new StringContent(requestBody, Encoding.UTF8, "application/json"));
                                else
                                {
                                    var body = Newtonsoft.Json.JsonConvert.SerializeObject(new
                                    {
                                        key = pem_Password,
                                        pkey = pem_PrivateKey,
                                        cert = pem_Content
                                    });
                                    httpResponse = await httpClient.PutAsync(
                                        string.Format("{0}/{1}", this.BaseRequestUrl, Adjust_DomainName(item.dominio)),
                                        new StringContent(body, Encoding.UTF8, "application/json"));
                                }

                                if (httpResponse.Content != null)
                                    response = await httpResponse.Content.ReadAsStringAsync();
                                if (!httpResponse.IsSuccessStatusCode)
                                    errorMessages += string.Format("StatusCode:{0}{3}ReasonPhrase:{1}{3}Headers:{2} Domain:{4}", httpResponse.StatusCode, httpResponse.ReasonPhrase, httpResponse.Headers, Environment.NewLine,item.dominio);
                                else
                                    ProvisionedItems.Add(Adjust_DomainName(item.dominio));
                            }
                        }
                        if (!string.IsNullOrEmpty(errorMessages))
                            throw new System.Net.WebException(errorMessages);
                    }
                }

                // Seem to need some wait
                System.Threading.Thread.Sleep(2000);
                /* Set Epages Flag */
                Set_HasSSLCertificate(domainName, true);

            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_SET_SSL_CERTIFICATE_EPAGES_FAILED
                    .AddPar(
                    string.Format("Domain:{0}", domainName),
                    string.Format("Request:{0}", this.BaseRequestUrl),
                    string.Format("Response:{0}", response),
                    string.Format("RequestBody:{0}", requestBody.Replace(pem_Password, "******"))), ex);
            }
        }

        public async Task DeleteDomain_Async(string domainName)
        {
            var request = string.Empty;
            var response = string.Empty;
            try
            {
                /* Set Epages Flag before uninstall */
                Set_HasSSLCertificate(domainName, false);
                /* Wait */ 
                System.Threading.Thread.Sleep(2000);
                using (var context = new ArubaTechnorailDAL().ArubaTechnorailContext)
                {
                    var adjustedDomain = Adjust_DomainName(domainName);
                    var epagesDomains = context.USP_SSLGetEpagesDomains(adjustedDomain).ToList();
                    var errorMessages = string.Empty;
                    if (epagesDomains != null && epagesDomains.Count > 0)
                    {
                        foreach (USP_SSLGetEpagesDomainsResult item in epagesDomains)
                        {
                            request = string.Format("{0}/{1}", this.BaseRequestUrl, Adjust_DomainName(item.dominio));

                            using (var httpClient = this.Create_HttpClient())
                            {
                                var httpResponse = await httpClient.DeleteAsync(request);
                                if (httpResponse.Content != null)
                                    response = await httpResponse.Content.ReadAsStringAsync();
                                if (!httpResponse.IsSuccessStatusCode)
                                    errorMessages += string.Format("StatusCode:{0}{3}ReasonPhrase:{1}{3}Headers:{2} Domain:{4}", httpResponse.StatusCode, httpResponse.ReasonPhrase, httpResponse.Headers, Environment.NewLine, item.dominio);
                                else
                                    UnprovisionedItems.Add(Adjust_DomainName(item.dominio));
                            }
                        }

                        if (!string.IsNullOrEmpty(errorMessages))
                            throw new System.Net.WebException(errorMessages);                        
                    }
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_REMOVE_SSL_CERTIFICATE_EPAGES_FAILED
                    .AddPar(
                    string.Format("Domain:{0}", domainName),
                    string.Format("Request:{0}", request),
                    string.Format("Response:{0}", response)), ex);
            }
        }
        
        public static string Adjust_DomainName(string domainName)
        {
            var wwwRegEx = new Regex(@"^www\.");
            var adjusted_DomainName = wwwRegEx.Replace(domainName, string.Empty);
            if (adjusted_DomainName == domainName)
            {
                var lnxRegEx = new Regex(@"^lnx\.");
                adjusted_DomainName = lnxRegEx.Replace(domainName, string.Empty);
            }
            if (adjusted_DomainName == domainName)
            {
                var winRegEx = new Regex(@"^win\.");
                adjusted_DomainName = winRegEx.Replace(domainName, string.Empty);
            }
            return adjusted_DomainName;
        }
    }

    public class DomainStatus
    {
        public bool certificate_status { get; set; }
        public string conf_file { get; set; }
        public bool config_status { get; set; }
        public string crt_file { get; set; }
        public string key_file { get; set; }
        public string server { get; set; }
    }
}