using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.SSLRobot.DAL.Entities;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper
{
    public class ArubaDrive_Provisioning_ServiceWrapper
    {
        private readonly string _provisioningIpAddress = string.Empty;

        public ArubaDrive_Provisioning_ServiceWrapper() { }

        public ArubaDrive_Provisioning_ServiceWrapper(string provisioningIP)
        {
            _provisioningIpAddress = provisioningIP;
        }

        private static string BaseRequestUrl
        {
            get { return ConfigurationManager.AppSettings["SslCertificate_HostingLinuxNew_Provisioning_V2_Url"].TrimEnd('/'); }
        }

        private static string ApiUser
        {
            get { return ConfigurationManager.AppSettings["SslCertificate_HostingLinux_New_Provisioning_Username"]; }
        }

        private static string ApiPassword
        {
            get { return ConfigurationManager.AppSettings["SslCertificate_HostingLinux_New_Provisioning_Password"]; }
        }

        public async Task DeleteDomain_Async(string domainName)
        {
            var request = $"{BaseRequestUrl}/delete/domain/{Adjust_DomainName(domainName)}";
            var response = string.Empty;
            try
            {
                response = await OperationsCommon.MakeLegacyLinuxHTTPRequest(request, string.Empty, OperationsCommon.RequestType.Post, GetAuthHeader());
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_REMOVE_SSL_CERTIFICATE_ARUBADRIVE_FAILED
                    .AddPar($"Domain:{domainName} Request Link:{request}",
                    string.Format("Response:{0}", response),
                     $"ArubaDriveService ---> DeleteDomain_Async() Error:{ex.Message}, Internal Error {ex?.InnerException?.Message}"), ex);
            }
        }

        public async Task DeployDomain_Async(SslCertificateProvisioning certificateProvisioning, Operations.SSLRobot.CSR CSR)
        {
            var response = string.Empty;
            var request = $"{BaseRequestUrl}/deploy/domain/{Adjust_DomainName(certificateProvisioning.DomainName_Installing)}";
            var requestContent = JsonConvert.SerializeObject(new
            {
                cert = certificateProvisioning.Certificate_PEM, 
                key = CSR.password, 
                pkey = CSR.private_encrypted_key,
            });

            try
            {
                response = await OperationsCommon.MakeLegacyLinuxHTTPRequest(request, requestContent, 
                    OperationsCommon.RequestType.Post, GetAuthHeader());
            }
            catch (Exception ex)
            {
                try 
                {
                    await UpdateDomain_Async(certificateProvisioning, CSR);
                }
                catch(Exception exInt)
                {
                    // ERR_SET_SSL_CERTIFICATE_ARUBADRIVE_FAILED ----> 3 AddPar
                    throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_SET_SSL_CERTIFICATE_ARUBADRIVE_FAILED
                    .AddPar($"DomainName:[{certificateProvisioning.DomainName}] Installing DomainName:[{certificateProvisioning.DomainName_Installing}]{Environment.NewLine}" +
                    $"Request Link:[{request}]{Environment.NewLine}Response:[{response}]{Environment.NewLine}" +
                    $"Error Main: [{ex.Message}] Request CSR_ID:[{certificateProvisioning.CSR_ID}]",
                    $"ArubaDriveService ---> DeployDomain_Async() Error Internnal:{exInt.Message}{Environment.NewLine} Error Internal 2:{exInt?.InnerException?.Message}"), ex);
                }
            }
        }

        public async Task UpdateDomain_Async(SslCertificateProvisioning certificateProvisioning, Operations.SSLRobot.CSR CSR)
        {
            var response = string.Empty;
            var request = $"{BaseRequestUrl}/deploy/domain/{Adjust_DomainName(certificateProvisioning.DomainName_Installing)}";
            var requestContent = JsonConvert.SerializeObject(new
            {
                cert = certificateProvisioning.Certificate_PEM,
                key = CSR.password,
                pkey = CSR.private_encrypted_key,
            });
            try
            {
                response = await OperationsCommon.MakeLegacyLinuxHTTPRequest(request, requestContent, 
                    OperationsCommon.RequestType.Put, GetAuthHeader());
            }
            catch (Exception ex)
            {
                // ERR_MAKE_SSL_CERTIFICATE_PROVISION_FAILED_PARAMETERIZED ---> 4 AddPar
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_MAKE_SSL_CERTIFICATE_PROVISION_FAILED_PARAMETERIZED
                    .AddPar($"DomainName:[{certificateProvisioning.DomainName}] Installing DomainName:[{certificateProvisioning.DomainName_Installing}]{Environment.NewLine}" +
                    $"Request:{request} Response:{response}",
                    $"RequestContent:{certificateProvisioning.CSR_ID}",
                    $"ArubaDriveService ---> UpdateDomain_Async() Error:{ex.Message}, Internal Error {ex?.InnerException?.Message}"), ex);
            }
        }

        public async Task<bool> Exists(string domainName_Install)
        {
            var request = $"{BaseRequestUrl}/api/provisioning/v2/domains";
            var headers = GetRequestHeaders(domainName_Install);
            try
            {
                var response = await OperationsCommon.MakeHTTPRequest(request, string.Empty, OperationsCommon.RequestType.Get, headers) ?? "";
                if (JsonConvert.DeserializeObject<dynamic[]>(response ?? "").FirstOrDefault(a => !(bool)a.stopbyaruba_status) == null && !domainName_Install.StartsWith("www"))
                {
                    // Try with www.
                    headers = GetRequestHeaders("www." + domainName_Install);
                    response = await OperationsCommon.MakeHTTPRequest(request, string.Empty, OperationsCommon.RequestType.Get, headers) ?? "";
                    if (JsonConvert.DeserializeObject<dynamic[]>(response ?? "").FirstOrDefault(a => !(bool)a.stopbyaruba_status) != null)
                        return true;
                }
                else
                    return true;
            }
            catch (Exception)
            { return false; }
            return false;
        }

        public async Task<dynamic> GetDomain(string domainName_Install)
        {
            var request = $"{BaseRequestUrl}/api/provisioning/v2/domains";
            var headers = GetRequestHeaders(domainName_Install);
            var response = string.Empty;
            try
            {
                response = await OperationsCommon.MakeHTTPRequest(request, string.Empty, OperationsCommon.RequestType.Get, headers) ?? "";
                if(JsonConvert.DeserializeObject<dynamic[]>(response ?? "").FirstOrDefault(a => !(bool)a.stopbyaruba_status) == null && !domainName_Install.StartsWith("www"))
                {
                    // Try with www.
                    headers = GetRequestHeaders("www." + domainName_Install);
                    response = await OperationsCommon.MakeHTTPRequest(request, string.Empty, OperationsCommon.RequestType.Get, headers) ?? "";
                }
            }
            catch (Exception ex)
            {
                // ERR_GET_DOMAIN_ARUBADRIVE_FAILED ---> 4 AddPar
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_GET_DOMAIN_ARUBADRIVE_FAILED
                    .AddPar($"DomainName:{domainName_Install}",
                    string.Format("Request:{0}", request),
                    string.Format("Response:{0}", response),
                     $"ArubaDriveService ---> GetDomain() Error:{ex.Message}, Internal Error {ex?.InnerException?.Message}"), ex);
            }
            return JsonConvert.DeserializeObject<dynamic[]>(response).FirstOrDefault(a => !(bool)a.stopbyaruba_status);
        }

        public async Task EditDomain_Async(dynamic domain)
        {
            var request = $"{BaseRequestUrl}/api/provisioning/v2/domains/{domain.id}";
            var response = string.Empty;
            try
            {
                var requestContent = JsonConvert.SerializeObject(domain);
                response = await OperationsCommon.MakeHTTPRequest(request, requestContent, OperationsCommon.RequestType.Put, GetAuthHeader());
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_EDIT_DOMAIN_LINUX_FAILED
                    .AddPar(
                    string.Format("Domain:{0}", domain.name),
                    string.Format("Request:{0}", request),
                    string.Format("Response:{0}", response),
                     $"ArubaDriveService --->  EditDomain_Async() Error:{ex.Message}, Internal Error {ex?.InnerException?.Message}"), ex);
            }
        }

        private static Dictionary<string, string> GetRequestHeaders(string domainName)
        {
            var headers = new Dictionary<string, string>(GetAuthHeader())
            {
                { 
                    "Filters", JsonConvert.SerializeObject(new[] 
                    { new { field = "name", @operator = "eq", value = domainName } }) 
                },
            };
            return headers;
        }

        private static Dictionary<string, string> GetAuthHeader()
        {
            try
            {
                return new Dictionary<string, string>() { { "Authorization", "Basic " + Convert.ToBase64String(Encoding.ASCII.GetBytes($"{ApiUser}:{ApiPassword}")) } };
            }
            catch (Exception ex)
            {
                throw (new Exception($"ArubaDriveService GetAuthHeader() ERROR: authHeader getting failed Message:{ex.Message}"));
            }
        }

        /// <summary>
        /// Remove www or lnx
        /// </summary>
        /// <param name="domainName"></param>
        /// <returns></returns>
        public static string Adjust_DomainName(string domainName)
        {
            return new Regex(@"^(www|lnx)\.").Replace(domainName, string.Empty);
        }
    }
}