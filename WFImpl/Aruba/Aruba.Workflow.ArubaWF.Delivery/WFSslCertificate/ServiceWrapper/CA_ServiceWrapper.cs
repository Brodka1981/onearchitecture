using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper
{
    public class CA_ServiceWrapper
    {
        public static readonly string SslCertificate_CA_Request_ExternalRA_Certificate_SubjectName = ConfigurationManager.AppSettings["SslCertificate_CA_Request_ExternalRA_Certificate_SubjectName"];

        public static readonly string SslCertificate_CA_Request_Url = ConfigurationManager.AppSettings["SslCertificate_CA_Request_Url"];

        public static readonly string SSL_TLS_Versions = ConfigurationManager.AppSettings["SSL_TLS_Versions"];
        public CA_ServiceWrapper()
        {
            ServicePointManager.Expect100Continue = true;
            if (string.IsNullOrEmpty(SSL_TLS_Versions))
            {
               ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
            }
            else
            {
                var versions = SSL_TLS_Versions.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                foreach(var version in versions)
                {
                    SecurityProtocolType securityProtocolType;
                    if (Enum.TryParse<SecurityProtocolType>(version.Trim(), out securityProtocolType))
                        ServicePointManager.SecurityProtocol |= securityProtocolType;
                } 
            }
        }

        public string LastRetrieveResponse { get; private set; }

        public Exception LastRetrieveException { get; private set; }

        public X509Certificate2 Get_ClientCertificate_From_Store()
        {
            var store = default(X509Store);
            try
            {
                store = new X509Store(StoreLocation.LocalMachine);
                store.Open(OpenFlags.ReadOnly);
#if DEBUG

                var cert = new X509Certificate2("F:\\Aruba-Settings\\certificati\\PKCS12_Credential_Web Services_Operatore_WSOPERATOR012345.p12", "9%&5Hg18u8w0lBA8p1");
                var x509Certificate2Collection = new X509Certificate2Collection(cert);
#else

                var x509Certificate2Collection = store.Certificates.Find(X509FindType.FindBySubjectName,
                    CA_ServiceWrapper.SslCertificate_CA_Request_ExternalRA_Certificate_SubjectName, false);
#endif
                if (x509Certificate2Collection.Count == 0)
                    throw new ApplicationException($"CA_ServiceWrapper ---> Get_ClientCertificate_From_Store() Certificate with SubjectName '{SslCertificate_CA_Request_ExternalRA_Certificate_SubjectName}' not found in X509Store of LocalMachine");

                return x509Certificate2Collection[0];
            }
            catch(Exception ex)
            {
                throw new Exception($"CA_ServiceWrapper ---> Get_ClientCertificate_From_Store() Error: {ex.Message}", ex);
            }
            finally
            {
                if (store != null)
                    store.Close();
            }
        }

        public async Task<Webra_Request_Response> Renewal_Async(string certificate_ID, string csr, bool rekeying, X509Certificate2 x509Certificate2 = null)
        {
            var response = string.Empty;
            var ADMIN_EMAIL = "teststaging@staff.aruba.it"; // TODO ->  CA Request => ADMIN_EMAIL ???
            var USER_EMAIL = "teststaging@staff.aruba.it"; // TODO -> CA Request => USER_EMAIL ???
            var request = SslCertificate_CA_Request_Url + "renew.json?certificateId=" +
                        certificate_ID + "&adminemail=" + ADMIN_EMAIL + "&useremail=" + USER_EMAIL +
                        "&policy=" + ConfigurationManager.AppSettings["SslCertificate_CA_Request_Policy"] +
                        "&rekeying=" + rekeying.ToString().ToLower() +
                        "&csrpem=" + csr
                            .Replace("-----BEGIN CERTIFICATE REQUEST-----", string.Empty)
                            .Replace("-----END CERTIFICATE REQUEST-----", string.Empty)
                            .Replace("\n", string.Empty)
                            .Replace(Environment.NewLine, string.Empty);

            try
            {
                using (var webra_HttpClient = this.Create_HttpClient(x509Certificate2))
                {
                    var httpResponse = await webra_HttpClient.GetAsync(request);
                    if (httpResponse.Content != null)
                        response = await httpResponse.Content.ReadAsStringAsync();
                    if (!httpResponse.IsSuccessStatusCode)
                        throw new WebException(string.Format($"CA_ServiceWrapper ---> Renewal_Async() certificate_ID:{certificate_ID} StatusCode:{{0}}{{3}}ReasonPhrase:{{1}}{{3}}Headers:{{2}}",
                            httpResponse.StatusCode, httpResponse.ReasonPhrase, httpResponse.Headers, Environment.NewLine));

                    var webra_request_Response = Newtonsoft.Json.JsonConvert.DeserializeObject<Webra_Request_Response>(response);
                    if (webra_request_Response == null)
                        throw new ApplicationException($"CA_ServiceWrapper ---> Renewal_Async() certificate_ID:{certificate_ID} Unable to deserialize response: {response}");

                    if (webra_request_Response.status != 0)
                        throw new ApplicationException(string.Format($"CA_ServiceWrapper ---> Renewal_Async() certificate_ID:{certificate_ID} response: {response} Status:{{0}}{{2}}Message:{{1}} )", webra_request_Response.status,
                                webra_request_Response.msg, Environment.NewLine));

                    return webra_request_Response;
                }
            }
            catch (Exception ex)
            {
                var exeption = new WorkflowOperationException(MessageCodesSslCertificate.ERR_CA_REQUEST_FAILED
                            .AddPar($"CA_ServiceWrapper ---> Renewal_Async() Certificate_ID:{certificate_ID} Request:{request.Substring(request.IndexOf("&csrpem="))} " +
                            $"Response:{response} Error:{ex.Message}, Internal Error {ex?.InnerException?.Message}", ex));
                LastRetrieveException = exeption;
                throw exeption;
            }
            finally
            {
                LastRetrieveResponse = response;
            }
        }

        public async Task<Webra_Request_Response> Request_Async(string certificate_CN, string csr, X509Certificate2 x509Certificate2 = null)
        {
            var response = string.Empty;
            var ADMIN_EMAIL = "teststaging@staff.aruba.it"; // TODO ->  CA Request => ADMIN_EMAIL ???
            var USER_EMAIL = "teststaging@staff.aruba.it"; // TODO -> CA Request => USER_EMAIL ???
            var request = SslCertificate_CA_Request_Url + "request.json?hostname=" +
                        certificate_CN + "&adminemail=" + ADMIN_EMAIL + "&useremail=" + USER_EMAIL +
                        "&policy=" + ConfigurationManager.AppSettings["SslCertificate_CA_Request_Policy"] +
                        "&csrpem=" + csr
                            .Replace("-----BEGIN CERTIFICATE REQUEST-----", string.Empty)
                            .Replace("-----END CERTIFICATE REQUEST-----", string.Empty)
                            .Replace("\n", string.Empty)
                            .Replace(Environment.NewLine, string.Empty);

            try
            {
                using (var webra_HttpClient = this.Create_HttpClient(x509Certificate2))
                {
                    var httpResponse = await webra_HttpClient.GetAsync(request);
                    if (httpResponse.Content != null)
                        response = await httpResponse.Content.ReadAsStringAsync();
                    if (!httpResponse.IsSuccessStatusCode)
                        throw new System.Net.WebException(string.Format($"CA_ServiceWrapper ---> Request_Async() certificate_CN:{certificate_CN} StatusCode:{{0}}{{3}}ReasonPhrase:{{1}}{{3}}Headers:{{2}}",
                            httpResponse.StatusCode, httpResponse.ReasonPhrase, httpResponse.Headers, Environment.NewLine));

                    var webra_request_Response = Newtonsoft.Json.JsonConvert.DeserializeObject<Webra_Request_Response>(response);
                    if (webra_request_Response == null)
                        throw new ApplicationException($"CA_ServiceWrapper ---> Request_Async() certificate_CN:{certificate_CN} Unable to deserialize response");

                    if (webra_request_Response.status != 0)
                    {
                        throw new ApplicationException(string.Format($"CA_ServiceWrapper ---> Request_Async() certificate_CN:{certificate_CN} Status:{{0}}{{2}}Message:{{1}})", webra_request_Response.status,
                                webra_request_Response.msg, Environment.NewLine));
                    }
                    return webra_request_Response;
                }
            }
            catch (Exception ex)
            {
                var exeption = new WorkflowOperationException(MessageCodesSslCertificate.ERR_CA_REQUEST_FAILED
                            .AddPar($"CA_ServiceWrapper ---> Request_Async() CertificateCN:{certificate_CN} Request:{request.Substring(request.IndexOf("&csrpem="))} " +
                            $"Response:{response} Error:{ex.Message}, Internal Error {ex?.InnerException?.Message}", ex));
                LastRetrieveException = exeption;
                throw exeption;
            }
            finally
            {
                LastRetrieveResponse = response; 
            }
        }

        public async Task<Webra_Retrieve_Response> Retrieve_Async(string request_ID, X509Certificate2 x509Certificate2 = null)
        {
            var request = SslCertificate_CA_Request_Url + "retrieve.json?requestid=" + request_ID;
            var response = string.Empty;
            try
            {
                using (var webra_HttpClient = this.Create_HttpClient(x509Certificate2))
                {
                    var httpResponse = await webra_HttpClient.GetAsync(request);
                    if (httpResponse.Content != null)
                    {
                        response = await httpResponse.Content.ReadAsStringAsync();
                        LastRetrieveResponse = response;
                    }
                    if (!httpResponse.IsSuccessStatusCode)
                        throw new WebException(string.Format($"CA_ServiceWrapper ---> Retrieve_Async() request_ID:{request_ID} StatusCode:{{0}}{{3}}ReasonPhrase:{{1}}{{3}}Headers:{{2}}",
                            httpResponse.StatusCode, httpResponse.ReasonPhrase, httpResponse.Headers, Environment.NewLine));

                    var webra_Retrieve_Response = Newtonsoft.Json.JsonConvert.DeserializeObject<Webra_Retrieve_Response>(response);

                    if (webra_Retrieve_Response == null)
                        throw new ApplicationException($"CA_ServiceWrapper ---> Retrieve_Async() request_ID:{request_ID} Unable to deserialize response");
                    if (webra_Retrieve_Response.status != 0)
                        throw new ApplicationException(string.Format($"CA_ServiceWrapper ---> Retrieve_Async() request_ID:{request_ID} Status:{{0}}{{2}}Message:{{1}})", webra_Retrieve_Response.status,
                                webra_Retrieve_Response.msg, Environment.NewLine));

                    return webra_Retrieve_Response;
                }
            }
            catch (Exception ex)
            {
                var exeption = new WorkflowOperationException(MessageCodesSslCertificate.ERR_CA_VERIFY_REQUEST_FAILED
                            .AddPar($"CA_ServiceWrapper ---> Retrieve_Async() RequestID:{request_ID} Request:{request} Response:{response}" +
                            $" Error:{ex.Message} Internal Error: {ex?.InnerException?.Message}"), ex);
                LastRetrieveException = exeption;
                throw exeption;
            }
            finally
            {
                LastRetrieveResponse = response;
            }
        }

        public async Task<Webra_CertInfo_Response> CertInfo_Async(string certificate_ID, X509Certificate2 x509Certificate2 = null)
        {
            var request = SslCertificate_CA_Request_Url + "certinfo.json?certificateid=" + certificate_ID;
            var response = string.Empty;
            try
            {
                using (var webra_HttpClient = this.Create_HttpClient(x509Certificate2))
                {
                    var httpResponse = await webra_HttpClient.GetAsync(request);
                    if (httpResponse.Content != null)
                        response = await httpResponse.Content.ReadAsStringAsync();
                    if (!httpResponse.IsSuccessStatusCode)
                        throw new WebException($"CA_ServiceWrapper ---> CertInfo_Async()  StatusCode:{httpResponse.StatusCode}" +
                            $"ReasonPhrase:{(httpResponse?.ReasonPhrase ?? "")} Headers:{httpResponse?.Headers}");

                    var webra_CertInfo_Response = Newtonsoft.Json.JsonConvert.DeserializeObject<Webra_CertInfo_Response>(response);
                    if (webra_CertInfo_Response == null)
                        throw new ApplicationException("CA_ServiceWrapper ---> CertInfo_Async() Unable to deserialize response");
                    if (webra_CertInfo_Response.status != 0)
                        throw new ApplicationException(string.Format($"CA_ServiceWrapper ---> CertInfo_Async() Status:{webra_CertInfo_Response.status} " +
                            $"Message:{webra_CertInfo_Response.msg}"));
                    return webra_CertInfo_Response;
                }
            }
            catch (Exception ex)
            {
                var exeption = new WorkflowOperationException(MessageCodesSslCertificate.ERR_CA_CERTINFO_FAILED
                            .AddPar($"CA_ServiceWrapper ---> CertInfo_Async() CertificateID:{certificate_ID} Request:{request}" +
                            $" Response:{response} Error:{ex.Message}, Internal Error {ex?.InnerException?.Message}"), ex);
                LastRetrieveException = exeption;
                throw exeption;
            }
            finally
            {
                LastRetrieveResponse = response;
            }
        }

        public async Task<Webra_ChangeStatus_Response> ChangeStatus(string certificate_ID, string operation, X509Certificate2 x509Certificate2 = null)
        {
            var request = SslCertificate_CA_Request_Url + "changestatus.json?certificateid=" + certificate_ID + "&operation=" + operation + "&reason=R0";
            var response = string.Empty;
            try
            {
                using (var webra_HttpClient = this.Create_HttpClient(x509Certificate2))
                {
                    var httpResponse = await webra_HttpClient.GetAsync(request);
                    if (httpResponse.Content != null)
                        response = await httpResponse.Content.ReadAsStringAsync();
                    if (!httpResponse.IsSuccessStatusCode)
                        throw new WebException(string.Format($"CA_ServiceWrapper ---> ChangeStatus() certificate_ID:{certificate_ID} StatusCode:{{0}}{{3}}ReasonPhrase:{{1}}{{3}}Headers:{{2}}",
                            httpResponse.StatusCode, httpResponse.ReasonPhrase, httpResponse.Headers, Environment.NewLine));

                    var deserializedResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<Webra_ChangeStatus_Response>(response);
                    if (deserializedResponse == null)
                        throw new ArgumentNullException("deserializedResponse", $"CA_ServiceWrapper ---> ChangeStatus() certificate_ID:{certificate_ID} Unable to deserialize response");
                    return deserializedResponse;
                }
            }
            catch (Exception ex)
            {
                var exeption = new WorkflowOperationException(MessageCodesSslCertificate.ERR_CA_CHANGE_STATUS_FAILED
                    .AddPar($"CA_ServiceWrapper ---> ChangeStatus() {operation} CertificateID:{certificate_ID} " +
                    $"Request:{request} Response:{response} Error:{ex?.Message}, Internal Error {ex?.InnerException?.Message}", ex));
                LastRetrieveException = exeption;
                throw exeption;
            }
            finally
            {
                LastRetrieveResponse = response;
            }
        }

        private HttpClient Create_HttpClient(X509Certificate2 x509Certificate2)
        {
            if (x509Certificate2 == null)
                x509Certificate2 = this.Get_ClientCertificate_From_Store();
            var webRequestHandler = new WebRequestHandler();
            webRequestHandler.ClientCertificates.Add(x509Certificate2);
            return new HttpClient(webRequestHandler, true);
        }

        public class Webra_Response
        {
            public int status { get; set; }
            public string msg { get; set; }
        }

        public class Webra_Request_Response : Webra_Response
        {
            public string requestid { get; set; }
        }

        public class Webra_Retrieve_Response : Webra_Response
        {
            public string requestid { get; set; }

            public string certificate { get; set; }
            public string certstatus { get; set; }

            public string certificateid { get; set; }


        }

        public class Webra_CertInfo_Response : Webra_Response
        {
            public string certstatus { get; set; }
            public string policy { get; set; }
            public string serialnumber { get; set; }
            public string notafter { get; set; } //YYYYMMDDHHMMSS
        }

        public class Webra_ChangeStatus_Response
        {
            public int status { get; set; }
            public string certificateid { get; set; }
            public string msg { get; set; }
        }
    }
}