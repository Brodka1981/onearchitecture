using Aruba.Business.DTO.Enums;
using Aruba.MessageBrokerSystem.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations
{
    public class HostingLinux_Provisioning_ServiceWrapper
    {
        private readonly string _provisioningIpAddress = string.Empty;
        public HostingLinux_Provisioning_ServiceWrapper()
        { }

        public HostingLinux_Provisioning_ServiceWrapper(string provisioningIpAddress)
        {
            _provisioningIpAddress = provisioningIpAddress;
        }

        private string BaseRequestUrl
        {
            get
            {
                return string.IsNullOrEmpty(this._provisioningIpAddress) ? 
                     ConfigurationManager.AppSettings["SslCertificate_HostingLinux_Provisioning_Url"] :
                     string.Format("https://{0}:15100", this._provisioningIpAddress);
            }
        }

        public async Task DeployDomain_Async(string domainName, string pem_Content, string pem_Password, string pem_PrivateKey)
        {
            var response = string.Empty;
            var request = string.Format("{0}/deploy/domain/{1}", this.BaseRequestUrl, Adjust_DomainName(domainName));
            var requestContent = Newtonsoft.Json.JsonConvert.SerializeObject(new
            {
                cert = pem_Content,
                key = pem_Password,
                pkey = pem_PrivateKey,
            });

            try
            {
                response = await OperationsCommon.MakeLegacyLinuxHTTPRequest(request, requestContent, OperationsCommon.RequestType.Post, GetAuthHeader());
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_SET_SSL_CERTIFICATE_LINUX_FAILED
                    .AddPar(
                    string.Format("Domain:{0}", domainName),
                    string.Format("Request:{0}", request),
                    string.Format("Response:{0}", response),
                    string.Format("HostingLinux_Provisioning_ServiceWrapper ---> DeployDomain_Async() RequestContent:{0}", requestContent.Replace(pem_Password, "******"))), ex);
            }
        }

        public async Task UpdateDomain_Async(string domainName, string pem_Content, string pem_Password, string pem_PrivateKey)
        {
            var response = string.Empty;
            var request = string.Format("{0}/deploy/domain/{1}", this.BaseRequestUrl, Adjust_DomainName(domainName));
            var requestContent = Newtonsoft.Json.JsonConvert.SerializeObject(new
            {
                cert = pem_Content,
                key = pem_Password,
                pkey = pem_PrivateKey,
            });

            try
            {
                response = await OperationsCommon.MakeLegacyLinuxHTTPRequest(request, requestContent, OperationsCommon.RequestType.Put, GetAuthHeader());
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_SET_SSL_CERTIFICATE_LINUX_FAILED
                    .AddPar(
                    string.Format("Domain:{0}", domainName),
                    string.Format("Request:{0}", request),
                    string.Format("Response:{0}", response),
                    string.Format("HostingLinux_Provisioning_ServiceWrapper ---> UpdateDomain_Async() RequestContent:{0}", requestContent.Replace(pem_Password, "******"))), ex);
            }
        }

        public async Task DeleteDomain_Async(string domainName)
        {
            var response = string.Empty;
            var adjustedDomain = Adjust_DomainName(domainName);
            var request = string.Format("{0}/delete/domain/{1}", this.BaseRequestUrl, adjustedDomain);

            try
            {
                response = await OperationsCommon.MakeLegacyLinuxHTTPRequest(request, string.Empty, OperationsCommon.RequestType.Post, GetAuthHeader());
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_REMOVE_SSL_CERTIFICATE_LINUX_FAILED
                    .AddPar(
                    string.Format("Domain:{0}", adjustedDomain),
                    string.Format("Request:{0}", request),
                    string.Format("HostingLinux_Provisioning_ServiceWrapper ---> DeleteDomain_Async() Response:{0}", response)), ex);
            }
        }

        public bool Exists(string domainName)
        {
            var request = string.Format("{0}/domain/{1}", this.BaseRequestUrl, Adjust_DomainName(domainName));
            try
            {
                var response = OperationsCommon.MakeLegacyLinuxHTTPRequest(request, string.Empty, OperationsCommon.RequestType.Get, GetAuthHeader()).Result;
                var dynamic = JsonConvert.DeserializeObject<dynamic>(response);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<dynamic> GetDomain_Async(string domainName)
        {
            var response = string.Empty;
            var request = string.Format("{0}/domain/{1}", this.BaseRequestUrl, Adjust_DomainName(domainName));
            try
            {
                response = await OperationsCommon.MakeLegacyLinuxHTTPRequest(request, string.Empty, OperationsCommon.RequestType.Get, GetAuthHeader());
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_GET_SSL_CERTIFICATE_LINUX_FAILED
                    .AddPar(
                    string.Format("Domain:{0}", domainName),
                    string.Format("Request:{0}", request),
                    string.Format("HostingLinux_Provisioning_ServiceWrapper ---> GetDomain_Async() Response:{0}", response)), ex);
            }

            return JsonConvert.DeserializeObject<dynamic>(response);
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
            return adjusted_DomainName;
        }

        private static Dictionary<string, string> GetAuthHeader()
        {
            var result = new Dictionary<string, string>();
            result.Add("Authorization", "Basic " + Convert.ToBase64String(Encoding.ASCII.GetBytes(
                     ConfigurationManager.AppSettings["SslCertificate_HostingLinux_Provisioning_Username"] + ":" +
                        ConfigurationManager.AppSettings["SslCertificate_HostingLinux_Provisioning_Password"])));
            return result;
        }
    }
}