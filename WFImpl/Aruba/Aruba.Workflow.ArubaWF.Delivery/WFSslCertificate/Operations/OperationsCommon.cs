using Aruba.Business.DTO.DELIVERY;
using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations
{
    internal class OperationsCommon
    {
        public static bool DomainCanRenew(string nomeDominio, DateTime dataScadenza)
        {
            var result = true;
            var tld = nomeDominio.Split('.').LastOrDefault().ToLowerInvariant();
            var dateNow = DateTime.Now.Date;

            if (tld == "eu")
            {
                if (dateNow.AddDays(-39).Subtract(dataScadenza.Date).TotalDays >= 0)
                    result = false;
            }
            else if (tld == "es")
            {
                if (dateNow.AddDays(-9).Subtract(dataScadenza.Date).TotalDays >= 0)
                    result = false;
            }
            else
            {
                if (dateNow.AddDays(-29).Subtract(dataScadenza.Date).TotalDays >= 0)
                    result = false;
            }
            return result;
        }

        public static void SetDomainNotValid(DELIVERY_ModelInterface delivery_ModelInterface, int serviceId, SslCertificateRenewLog log)
        {
            delivery_ModelInterface.SetSslCertificateServicesNotRenew(serviceId, true);
            log.DomainExpiredOrNotValidOrder = true;
        }

        internal static async Task<string> MakeHTTPRequest(string request, string requestContent, RequestType callType, IDictionary<string, string> headers = null)
        {
            var makeHTTPRequest2_Result = await OperationsCommon.MakeHTTPRequest2(request, requestContent, callType, headers);
            return makeHTTPRequest2_Result.response;
        }

        internal static async Task<string> MakeLegacyLinuxHTTPRequest(string request, string requestContent, RequestType callType, IDictionary<string, string> headers = null)
        {
            var makeHTTPRequest2_result = 
                await OperationsCommon.MakeHTTPRequest2(request, requestContent, callType, headers);
           
            if (makeHTTPRequest2_result.response != null 
                && makeHTTPRequest2_result.response.IndexOf("\"ERROR\"", 0, StringComparison.OrdinalIgnoreCase) > -1)
            {
                throw new System.Net.WebException(
                    string.Format("StatusCode:{0}{3}ReasonPhrase:{1}{3}Headers:{2}{3}Body:{4}", 
                    makeHTTPRequest2_result.httpResponse.StatusCode, makeHTTPRequest2_result.httpResponse.ReasonPhrase, makeHTTPRequest2_result.httpResponse.Headers, Environment.NewLine, makeHTTPRequest2_result.response));
            }
            return makeHTTPRequest2_result.response;
        }

        private static async Task<dynamic> MakeHTTPRequest2(string request, string requestContent, RequestType callType, IDictionary<string, string> headers = null)
        {
            HttpResponseMessage httpResponse;
            using (var httpClient = CreateHttpClient())
            {
                if (headers != null)
                    foreach (var header in headers)
                        httpClient.DefaultRequestHeaders.Add(header.Key, header.Value);
                

                switch (callType)
                {
                    case RequestType.Get:
                        httpResponse = await httpClient.GetAsync(request);
                        break;
                    case RequestType.Put:
                        var httpContent = new StringContent(requestContent, Encoding.UTF8, "application/json");
                        httpContent.Headers.Remove("Content-Type");
                        httpContent.Headers.Add("Content-Type", "application/json");
                        httpResponse = await httpClient.PutAsync(request, httpContent);
                        break;
                    case RequestType.Post:
                        httpContent = new StringContent(requestContent, Encoding.UTF8, "application/json");
                        httpContent.Headers.Remove("Content-Type");
                        httpContent.Headers.Add("Content-Type", "application/json");
                        httpResponse = await httpClient.PostAsync(request, httpContent);
                        break;
                    case RequestType.Delete:
                        httpResponse = await httpClient.GetAsync(request);
                        break;
                    default:
                        throw new NotImplementedException("callType not implemented:" + callType);
                }
            }

            var response = string.Empty;
            if (httpResponse.Content != null)
                response = await httpResponse.Content.ReadAsStringAsync();
            if (!httpResponse.IsSuccessStatusCode)     
                throw new System.Net.WebException(string.Format("StatusCode:{0}{3}ReasonPhrase:{1}{3}Headers:{2}{3}Body:{4}", 
                    httpResponse.StatusCode, httpResponse.ReasonPhrase, httpResponse.Headers, Environment.NewLine, response));        
            return new
            {
                httpResponse,
                response
            };
        }

        private static HttpClient CreateHttpClient()
        {
            var webRequestHandler = new WebRequestHandler();
            webRequestHandler.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => { return true; };
            var httpClient = new HttpClient(webRequestHandler);
            return httpClient;
        }

        public static string GetHostedIP(SslCertificateInstallServiceHostingType hostingType, string domainName)
        {
            var hostedIp = string.Empty;
            switch (hostingType)
            {
                case SslCertificateInstallServiceHostingType.BaseKit:
                    return ConfigurationManager.AppSettings.Get("SslCertificate_ArubaIp_BaseKit");
                case SslCertificateInstallServiceHostingType.Flazio:
                    return ConfigurationManager.AppSettings.Get("SslCertificate_ArubaIp_Flazio");
                case SslCertificateInstallServiceHostingType.Epages:
                    return ConfigurationManager.AppSettings.Get("SslCertificate_ArubaIp_Epages");
                case SslCertificateInstallServiceHostingType.Swite:
                    var switeGetStatusResponse = OPVerifySslCertificateProvision.GetSwiteStatus(domainName);
                    return (switeGetStatusResponse != null) ? switeGetStatusResponse.ip : ConfigurationManager.AppSettings.Get("SslCertificate_ArubaIp_Swite");
                case SslCertificateInstallServiceHostingType.Windows:
                case SslCertificateInstallServiceHostingType.Linux:
                case SslCertificateInstallServiceHostingType.LinuxNew:
                    return new HostingTypeRecognizer().GetHostedDomainIpAddress(domainName);
                case SslCertificateInstallServiceHostingType.ArubaDrive: // ArubaDrive hosting type does not need hosted IP for SSL certificate verification
                case SslCertificateInstallServiceHostingType.Redirect: // Redirect hosting type does not need hosted IP for SSL certificate verification
                case SslCertificateInstallServiceHostingType.HostingCDN: // HostingCDN hosting type does not need hosted IP for SSL certificate verification
                    return "";
                default: return "";
            }
        }

        public static bool VerifyCertificateWithOpenSSL(string domainName, string DomainName_Install, SslCertificateInstallServiceHostingType SslCertificateInstallServiceHostingType)
        {
            var installDomainName = DomainName_Install;
            try
            {
                // change installed domain name for BaseKit hosting type
                if (SslCertificateInstallServiceHostingType == SslCertificateInstallServiceHostingType.BaseKit)
                {
                    var _techno_ReadModelInterface = new TECHNO_SERV_ReadModelInterface(null);
                    var basekitDomains = _techno_ReadModelInterface.SSLGetBasekitDomains(domainName);
                    if (basekitDomains != null && basekitDomains.Count > 0)
                        installDomainName = basekitDomains.First().dominio;
                }
                // change installed domain name for Flazio hosting type
                else if (SslCertificateInstallServiceHostingType == SslCertificateInstallServiceHostingType.Flazio)
                {
                    var _techno_ReadModelInterface = new TECHNO_SERV_ReadModelInterface(null);
                    var domains = _techno_ReadModelInterface.SSLGetFlazioDomains(domainName);
                    if (domains != null && domains.Count > 0)
                        installDomainName = domains.First().dominio;
                }
                else if(SslCertificateInstallServiceHostingType == SslCertificateInstallServiceHostingType.Redirect)
                {
                    var response = "";
                    if (new Redirect_ServiceWrapper().Exist(domainName) && new Redirect_ServiceWrapper().SslStatus(domainName, out response))
                        return true;
                    return false;
                }
                else if(SslCertificateInstallServiceHostingType == SslCertificateInstallServiceHostingType.ArubaDrive)
                {
                    if (new ArubaDrive_Provisioning_ServiceWrapper().Exists(domainName).Result && 
                        (bool)new ArubaDrive_Provisioning_ServiceWrapper().GetDomain(domainName).Result.ssl_status)
                        return true;
                    return false;
                }

                var hostedIp = GetHostedIP(SslCertificateInstallServiceHostingType, installDomainName);
                if (string.IsNullOrWhiteSpace(hostedIp))
                    return false;
                
                var openSsl = new OpenSsl();
                var ips = string.IsNullOrEmpty(hostedIp) ? new string[] { "" } : (";" + hostedIp).Split(';');
                foreach (var ip in ips)
                {
                    if (!string.IsNullOrWhiteSpace(ip))
                    {
                        try
                        {
                            // run SSL certificate check with using OpenSSL
                            openSsl.GetRemoteCertSerial(installDomainName, ip);
                            if (!openSsl.Result.HasError)
                                return true; // there is the certificate on the host
                        }
                        catch (Exception)
                        {
                            continue; // next ip
                        }
                    }
                }
            }
            catch (Exception)
            {
                return false;
            }
            return false;
        }

        internal enum RequestType
        {
            Post,
            Put,
            Get,
            Delete
        }
    }
}