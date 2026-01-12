using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations;
using System.Net;
using System.Web;
using System.Text.RegularExpressions;
using System.Web.UI.WebControls;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Technorail.DAL;
using System.Security.Policy;
using Aruba.Business.DTO.Enums;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper
{
    public class Redirect_ServiceWrapper
    {
        private string OW_Url => ConfigurationManager.AppSettings["Redirect_OW_v2_Url"];
        public Redirect_ServiceWrapper() { }

        public bool Exist(string domainName, bool ignoreExeption = false)
        {
            var uri = "";
            var response = "";
            if (string.IsNullOrEmpty(domainName) || string.IsNullOrWhiteSpace(domainName))
                return false;
            try
            {
                uri = $"{OW_Url.TrimEnd('/')}/{domainName}";
                response = OperationsCommon.MakeHTTPRequest(uri, "", OperationsCommon.RequestType.Get, GetAuthHeader()).Result;
                return response.Contains(domainName);
            }
            catch(Exception ex)
            {
                if (ignoreExeption)
                    return false;
                else
                    throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_MAKE_SSL_CERTIFICATE_PROVISION_FAILED,
                        $"Redirect ---> Exist() error for {domainName}  URL: - {uri} Response: - {response} EX: - {ex.Message}");
            }
        }

        public bool SslStatus(string domainName, out string response)
        {
            response = string.Empty;
            try
            {
                var uri = $"{OW_Url.TrimEnd('/')}/{domainName}";
                response = OperationsCommon.MakeHTTPRequest(uri, "", OperationsCommon.RequestType.Get, GetAuthHeader()).Result.ToLower();
                if(string.IsNullOrEmpty(response))
                {
                    uri = $"{OW_Url.TrimEnd('/')}/{(domainName.StartsWith("www.") ? domainName.Substring(4) : "www." + domainName)}";
                    var resp2 = OperationsCommon.MakeHTTPRequest(uri, "", OperationsCommon.RequestType.Get, GetAuthHeader()).Result.ToLower();
                    if (!string.IsNullOrEmpty(resp2))
                        response = resp2;
                }
                return bool.Parse(new Regex("\"ssl_status\":\\s?(\\w+),").Matches(response).Cast<Match>().FirstOrDefault().Groups.Cast<Group>().Last().Value.Trim());
            }
            catch
            {
                return false;
            }
        }

        public bool Renew(string domainName, string pKey, string cert, string password)
        {
            var requestContent = new StringBuilder();
            var response = "";
            requestContent.Append("{ \"pkey\":\"" + pKey.Replace("\r\n", "\\n").Replace("\n", "\\n") + "\",");
            requestContent.Append("\r\n \"cert\":\"" + cert.Replace("\r\n", "\\n").Replace("\n", "\\n") + "\",");
            requestContent.Append("\r\n\"key\":\"" + password.Replace("\r\n", "").Replace("\n", "") + "\"}");
            var json = requestContent.ToString();
            var uri = "";
            try
            {
                uri = $"{OW_Url.TrimEnd('/')}/{domainName}/ssl";
                response = OperationsCommon.MakeHTTPRequest(uri, json, OperationsCommon.RequestType.Put, GetAuthHeader()).Result;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_MAKE_SSL_CERTIFICATE_PROVISION_FAILED,
                    $"Redirect ---> Renew() error for {domainName}  URL: - {uri} Request - {json} Response: - {response} EX: - {ex.Message}");
            }
            return true;
        }

        public bool Provisioning(string domainName, string pKey, string cert, string password)
        {
            var requestContent = new StringBuilder();
            var response = "";
            var uri = "";
            requestContent.Append("{ \"pkey\":\"" + pKey.Replace("\r\n", "\\n").Replace("\n", "\\n") + "\",");
            requestContent.Append("\r\n \"cert\":\"" + cert.Replace("\r\n", "\\n").Replace("\n", "\\n") + "\",");
            requestContent.Append("\r\n\"key\":\"" + password.Replace("\r\n", "").Replace("\n", "") + "\"}");
            var json = requestContent.ToString();
            try
            {
                uri = $"{OW_Url.TrimEnd('/')}/{domainName}/ssl";
                response = OperationsCommon.MakeHTTPRequest(uri, json, OperationsCommon.RequestType.Post, GetAuthHeader()).Result;
            }
            catch(Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_MAKE_SSL_CERTIFICATE_PROVISION_FAILED, 
                    $"Redirect ---> Provisioning() error for {domainName} URL: - {uri} Request - {json} Response: - {response} EX: - {ex.Message}");
            }
            return true;
        }

        public bool Unprovisioning(string domainName)
        {
            var uri = "";
            var response = "";
            try
            {
                uri = $"{OW_Url.TrimEnd('/')}/{domainName}";
                response = OperationsCommon.MakeHTTPRequest(uri, "", OperationsCommon.RequestType.Delete, GetAuthHeader()).Result;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_MAKE_SSL_CERTIFICATE_PROVISION_FAILED,
                    $"Redirect ---> Unprovisioning() error for {domainName} URL: - {uri} Response: - {response} EX: - {ex.Message}");
            }
            return true;
        }

        private static Dictionary<string, string> GetAuthHeader()
        {
            var result = new Dictionary<string, string>();
            result.Add("Authorization", "Basic " + Convert.ToBase64String(Encoding.ASCII.GetBytes(
                     ConfigurationManager.AppSettings["SslCertificate_HostingLinux_New_Provisioning_Username"] + ":" +
                     ConfigurationManager.AppSettings["SslCertificate_HostingLinux_New_Provisioning_Password"])));
            return result;
        }
    }
}