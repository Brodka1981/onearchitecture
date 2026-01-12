using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences.LoginService;
using Aruba.SSLRobot.DAL.Entities;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations
{
    public class HostingLinuxNew_Provisioning_ServiceWrapper
    {
        private readonly string _provisioningIpAddress = string.Empty;
        private static readonly string _sslCertificate_HostingLinux_New_Provisioning_Username = ConfigurationManager.AppSettings["SslCertificate_HostingLinux_New_Provisioning_Username"];
        private static readonly string _sslCertificate_HostingLinux_New_Provisioning_Password = ConfigurationManager.AppSettings["SslCertificate_HostingLinux_New_Provisioning_Password"];

        public HostingLinuxNew_Provisioning_ServiceWrapper()
        { }

        public HostingLinuxNew_Provisioning_ServiceWrapper(string provisioningIpAddress)
        {
            _provisioningIpAddress = provisioningIpAddress;
        }

        private string BaseRequestUrl
        {
            get
            {
                return (string.IsNullOrEmpty(this._provisioningIpAddress)) ?
                    ConfigurationManager.AppSettings["SslCertificate_HostingLinuxNew_Provisioning_Url"] :
                    string.Format("https://{0}:15100", this._provisioningIpAddress);
            }
        }

        private string BaseRequestUrl_V2
        {
            get
            {
                return ConfigurationManager.AppSettings["SslCertificate_HostingLinuxNew_Provisioning_V2_Url"].TrimEnd('/');
            }
        }

        public async Task DeployDomain_Async(SslCertificateProvisioning certificateProvisioning, SSLRobot.CSR CSR)
        {
            /* Added custom provisioning url */
            var ajustedDomainName = Adjust_DomainName(certificateProvisioning.DomainName_Installing);
            var request = $"{this.BaseRequestUrl}/deploy/domain/{ajustedDomainName}";
            var response = string.Empty;
            var requestContent = JsonConvert.SerializeObject(new
            {
                cert = certificateProvisioning.Certificate_PEM,
                key = CSR.password,
                pkey = CSR.private_encrypted_key,
            });

            try
            {
                response = await OperationsCommon.MakeLegacyLinuxHTTPRequest(request, requestContent, OperationsCommon.RequestType.Post, GetAuthHeader());
            }
            catch (Exception ex)
            {
                try { await UpdateDomain_Async(certificateProvisioning, CSR); }
                catch 
                {
                    throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_MAKE_SSL_CERTIFICATE_PROVISION_FAILED_PARAMETERIZED
                  .AddPar(
                  string.Format("DeployDomain_Async Domain:{0}", ajustedDomainName),
                  string.Format("Request:{0}", request),
                  string.Format("Response:{0}", response),
                  string.Format("HostingLinuxNew_Provisioning_ServiceWrapper --->  DeployDomain_Async() Request:{0}", certificateProvisioning.CSR_ID)), ex);
                }
            }
        }

        public async Task UpdateDomain_Async(SslCertificateProvisioning certificateProvisioning, SSLRobot.CSR CSR)
        {
            var adjustedDomainName = Adjust_DomainName(certificateProvisioning.DomainName_Installing);
            var request = $"{this.BaseRequestUrl.TrimEnd('/')}/deploy/domain/{adjustedDomainName}";
            var response = string.Empty;
            var requestContent = JsonConvert.SerializeObject(new
            {
                cert = certificateProvisioning.Certificate_PEM,
                key = CSR.password,
                pkey = CSR.private_encrypted_key,
            });
            try
            {
                response = await OperationsCommon.MakeLegacyLinuxHTTPRequest(request, requestContent, OperationsCommon.RequestType.Put, GetAuthHeader());
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_MAKE_SSL_CERTIFICATE_PROVISION_FAILED_PARAMETERIZED
                    .AddPar(
                    string.Format("Domain:{0}", adjustedDomainName),
                    string.Format("Request:{0}", request),
                    string.Format("Response:{0}", response),
                    string.Format("HostingLinuxNew_Provisioning_ServiceWrapper ---> UpdateDomain_Async() CSR_ID:{0}", certificateProvisioning.CSR_ID), ex));
            }
        }

        public async Task DeleteDomain_Async(string domainName)
        {
            var ajustedDomainName = Adjust_DomainName(domainName);
            var request = $"{this.BaseRequestUrl.TrimEnd('/')}/delete/domain/{ajustedDomainName}";
            var response = string.Empty;
            try
            {
                response = await OperationsCommon.MakeLegacyLinuxHTTPRequest(request, string.Empty, OperationsCommon.RequestType.Post, GetAuthHeader());
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_REMOVE_SSL_CERTIFICATE_LINUX_FAILED
                    .AddPar(
                    string.Format("Domain:{0}", ajustedDomainName),
                    string.Format("Request:{0}", request),
                    string.Format("HostingLinuxNew_Provisioning_ServiceWrapper ---> UpdateDomain_Async() Response:{0}", response)), ex);
            }
        }

        public async Task EditDomain_Async(dynamic domain)
        {
            var request = $"{this.BaseRequestUrl_V2}/api/provisioning/v2/domains/{domain?.id}";
            var response = string.Empty;
            var requestContent = "";
            try
            {
                requestContent = JsonConvert.SerializeObject(domain);
                response = await OperationsCommon.MakeHTTPRequest(request, requestContent, OperationsCommon.RequestType.Put, GetAuthHeader());
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_EDIT_DOMAIN_LINUX_FAILED
                    .AddPar(
                    string.Format("Domain:{0}", domain?.name ?? "[domain?.name is NULL]") ,
                    string.Format("Request:{0} RequestContent:{1}", request, requestContent),
                    string.Format("HostingLinuxNew_Provisioning_ServiceWrapper ---> EditDomain_Async() Response:{0}", response)), ex);
            }
        }

        public bool Exists(string domainName_Install)
        {
            var request = $"{this.BaseRequestUrl_V2}/api/provisioning/v2/domains";
            var headers = GetRequestHeaders(Adjust_DomainName(domainName_Install));
            try
            {
                var response = OperationsCommon.MakeHTTPRequest(request, string.Empty, OperationsCommon.RequestType.Get, headers).Result;
                return JsonConvert.DeserializeObject<dynamic[]>(response).FirstOrDefault(a => !(bool)a.stopbyaruba_status) != null;
            }
            catch
            {
                return false;
            }
        }

        public async Task<dynamic> GetDomain(string domainName_Install)
        {      
            var request = $"{this.BaseRequestUrl_V2}/api/provisioning/v2/domains";
            var headers = GetRequestHeaders(Adjust_DomainName(domainName_Install));
            var response = string.Empty;
            try
            {
                response = await OperationsCommon.MakeHTTPRequest(request, string.Empty, OperationsCommon.RequestType.Get, headers);
                return JsonConvert.DeserializeObject<dynamic[]>(response).FirstOrDefault(a => !(bool)a.stopbyaruba_status);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_GET_DOMAIN_LINUX_FAILED
                    .AddPar(
                    string.Format("DomainName:{0}", domainName_Install),
                    string.Format("IPAddress:{0}", ""),
                    string.Format("Request:{0}", request),
                    string.Format("HostingLinuxNew_Provisioning_ServiceWrapper --->  GetDomain() Response:{0}", response)), ex);
            }          
        }

        private static string Adjust_DomainName(string domainName)
        {
            var wwwRegEx = new Regex(@"^www\.");
            var adjusted_DomainName = wwwRegEx.Replace(domainName, string.Empty);
            if (adjusted_DomainName == domainName)
            {
                var lnxRegEx = new Regex(@"^lnx\.");
                adjusted_DomainName = lnxRegEx.Replace(domainName, string.Empty);
            }
            return adjusted_DomainName;
        }

        private static Dictionary<string, string> GetAuthHeader()
        {
            var result = new Dictionary<string, string>();
            result.Add("Authorization", "Basic " + Convert.ToBase64String(Encoding.ASCII.GetBytes(string.Format("{0}:{1}", ConfigurationManager.AppSettings["SslCertificate_HostingLinux_New_Provisioning_Username"], ConfigurationManager.AppSettings["SslCertificate_HostingLinux_New_Provisioning_Password"]))));
            return result;
        }

        private static Dictionary<string, string> GetRequestHeaders(string domainName, string ipAddress = null)
        {
            string serializedFilters;
            if (string.IsNullOrWhiteSpace(ipAddress))
            {
                var filters = new[]
                {
                    new { field = "name", @operator = "eq", value = domainName },
                };
                serializedFilters = Newtonsoft.Json.JsonConvert.SerializeObject(filters);
            }
            else
            {
                var filters = new[]
                {
                    new { field = "name", @operator = "eq", value = domainName },
                    new { field = "parent_publicip_ip", @operator = "eq", value = ipAddress }
                };
                serializedFilters = Newtonsoft.Json.JsonConvert.SerializeObject(filters);
            }            

            var headers = new Dictionary<string, string>()
            {
                {
                    "Filters", serializedFilters
                },
                {
                    "Authorization", "Basic " + Convert.ToBase64String(Encoding.ASCII.GetBytes(string.Format("{0}:{1}", _sslCertificate_HostingLinux_New_Provisioning_Username, _sslCertificate_HostingLinux_New_Provisioning_Password)))
                }
            };

            return headers;
        }
    }
}