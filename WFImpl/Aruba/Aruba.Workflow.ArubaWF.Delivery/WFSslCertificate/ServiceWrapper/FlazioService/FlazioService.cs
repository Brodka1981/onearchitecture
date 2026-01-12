using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net.Http;
using System.Web;
using HttClientBase;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper
{
    public class FlazioService
    {
        public string BaseUrl { get; }
        public string ApiKey { get; }
        public string ApiPassword { get; }

        private const string FlazioInt_UrlWebApi = "FlazioInt_UrlWebApi";
        private const string FlazioInt_ApiKey = "FlazioInt_ApiKey";
        private const string FlazioInt_ApiPassword = "FlazioInt_ApiPassword";
        private readonly int limit = 1000;

        public FlazioService()
        {
            BaseUrl = SafeGetConfigMissing(FlazioInt_UrlWebApi);
            ApiKey = SafeGetConfigMissing(FlazioInt_ApiKey);
            ApiPassword = SafeGetConfigMissing(FlazioInt_ApiPassword);
        }
        public int GetSiteRef(string domainName)
        {
            var sitesResponseInt = Sites(limit, domainName);
            int siteRef = sitesResponseInt.Result && sitesResponseInt.Data != null && sitesResponseInt.Data.Count > 0 ? sitesResponseInt.Data[0].Ref : 0;
            if (siteRef == 0)
                throw new ApplicationException($"FlazioService ---> GetSiteRef() Site not found for domain: {domainName}");
            return siteRef;
        }

        //e.g https://rest.supersite.devops.aruba.it/ssl-cert/467845
        public AddSSLResponseInt AddSsl(int siteRef, EditMappedCertificateRequestInt request)
        {
            string url = string.Empty;
            try
            {
                url = CombineUrl(BaseUrl, $"/ssl-cert/{siteRef}");
                var httpRequest = new HttpClientRequest<EditMappedCertificateRequestInt>()
                {
                    Url = url,
                    Param = request,
                    AdditionalHeaders = GetAdditionalHeaders()
                };

                using (HttpClient httpClient = new HttpClient())
                {
                    HttpClientService httpClientService = new HttpClientService(httpClient);
                    var response = httpClientService.PutRequestAsync<EditMappedCertificateRequestInt, AddSSLResponseInt>(httpRequest).ConfigureAwait(false);
                    return response.GetAwaiter().GetResult().Content;
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"FlazioService ---> AddSsl() ERROR: url: {url} domain: {request.Domain} error: {ex.Message} StackTrace: {ex.StackTrace}");
            }
        }
        
        public DeleteDomainResponseInt DeleteSsl(int siteRef, DeleteDomainRequestInt request)
        {
            string url = string.Empty;
            try
            {
                url = CombineUrl(BaseUrl, $"/ssl-cert/{siteRef}?domain={HttpUtility.UrlEncode(request.Domain)}");
                var httpRequest = new HttpClientRequest<DeleteDomainRequestInt>()
                {
                    Url = url,
                    Param = null,
                    AdditionalHeaders = GetAdditionalHeaders()
                };

                using (HttpClient httpClient = new HttpClient())
                {
                    HttpClientService httpClientService = new HttpClientService(httpClient);
                    var response = httpClientService.DeleteRequestAsync<DeleteDomainRequestInt, DeleteDomainResponseInt>(httpRequest).ConfigureAwait(false);
                    return response.GetAwaiter().GetResult().Content;
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"FlazioService ---> DeleteSsl() url: {url} domain:{request.Domain} error: {ex.Message} StackTrace: {ex.StackTrace}");
            }
        }
        #region SafeGetConfigMissing

        public string _SafeGetConfigMissing(string name)
        {
            return SafeGetConfigMissing(name);
        }

        private string SafeGetConfigMissing(string name)
        {
            string value = ConfigurationManager.AppSettings.Get(name);
            if (string.IsNullOrEmpty(value))
                throw new ApplicationException($"FalzioService Configuration Error: {name} is missing in configuration file");
            return value;
        }
        #endregion
        private Dictionary<string, string> GetAdditionalHeaders() => new Dictionary<string, string> { { ApiKey, ApiPassword } };
        
        #region Sites
        private SitesResponseInt Sites(int limit, string domain)
        {
            string url = string.Empty;
            try
            {
                url = CombineUrl(BaseUrl, $"/sites?limit={limit}&domain={HttpUtility.UrlEncode(domain)}");

                using (HttpClient httpClient = new HttpClient())
                {
                    return 
                        new HttpClientService(httpClient).GetRequestAsync<SitesRequestInt, SitesResponseInt>(new HttpClientRequest<SitesRequestInt>()
                        {
                            Url = url,
                            Param = null,
                            AdditionalHeaders = GetAdditionalHeaders()
                        })
                        .ConfigureAwait(false).GetAwaiter().GetResult().Content;
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"FlazioService ---> Sites() url: {url} domain: {domain} error:  {ex.Message} StackTrace: {ex.StackTrace}");
            }
        }
        #endregion

        public static string CombineUrl(string baseUrl, string relativeUrl)
        {
            if (string.IsNullOrEmpty(baseUrl))
                throw new ArgumentException("FlazioService ---> CombineUrl() Base URL can not be null or empty", nameof(baseUrl));
            else if (string.IsNullOrEmpty(relativeUrl))
                throw new ArgumentException("FlazioService ---> CombineUrl() Relative URL can not be null or empty", nameof(relativeUrl));
            return string.Format("{0}/{1}", baseUrl.TrimEnd('/'), relativeUrl.TrimStart('/'));
        }
    }
}
