using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.Swite
{
    public class SwiteServiceWrapper
    {

        public SwiteApiResponse DeleteSSL(string domainName)
        {
            var apiResponse = new SwiteApiResponse<DeleteDomainResponse>();

            try
            {
                apiResponse = SwiteIntWebApiHelper.SwiteIntWebApiExecute(authResult =>
                {
                    var apiRequest = new SwiteApiRequest<DeleteDomainRequest>
                    {
                        AuthToken = authResult.AccessToken
                    };
                    return new SwiteWebApiCaller(SwiteWebApiType.SwiteInt)
                     .CallEncodedWebApiDelete<DeleteDomainRequest, DeleteDomainResponse>(
                            apiRequest, "ssl", new Dictionary<string, string>
                            {
                                {"domain", domainName}
                            });
                });
            }
            catch (Exception ex)
            {
                return new SwiteApiResponse() { Success = false, Exception = ex };
            }
            return apiResponse;
        }

        public SwiteApiResponse AddSSL(string domainName, string pem_PrivateKey, string pem_Content)
        {

            var apiResponse = new SwiteApiResponse<HttpResponseMessage>();

            try
            {
                apiResponse = SwiteIntWebApiHelper.SwiteIntWebApiExecute(authResult =>
                {
                    var apiRequest = new SwiteApiRequest<AddSSLRequest>
                    {
                        AuthToken = authResult.AccessToken
                    };
                    apiRequest.Body = new AddSSLRequest()
                    {
                        key = pem_PrivateKey,
                        cert = pem_Content

                    };
                    return new SwiteWebApiCaller(SwiteWebApiType.SwiteInt)
                     .CallEncodedWebApiPut<AddSSLRequest, HttpResponseMessage>(
                            apiRequest, "ssl", new Dictionary<string, string>
                            {
                                {"domain", domainName}
                            });
                });
            }
            catch(Exception ex)
            {
                return new SwiteApiResponse() { Success = false, Exception = ex };
            }

            return apiResponse;
        }

        public SwiteApiResponse DeleteDomain(string login, string domainName)
        {
            var apiResponse = new SwiteApiResponse<DeleteDomainResponse>();
            apiResponse = SwiteIntWebApiHelper.SwiteIntWebApiExecute(authResult =>
            {
                var apiRequest = new SwiteApiRequest<DeleteDomainRequest>
                {
                    AuthToken = authResult.AccessToken
                };

                return new SwiteWebApiCaller(SwiteWebApiType.SwiteInt)
                 .CallEncodedWebApiDelete<DeleteDomainRequest, DeleteDomainResponse>(
                        apiRequest, "domains", new Dictionary<string, string>
                        {
                            {"Login", login},
                            {"Domain", domainName}
                        });
            });
            return apiResponse;
        }

        public SwiteApiResponse<GetStatusResponse> GetStatus(string login, string domainName)
        {
            var apiResponse = new SwiteApiResponse<GetStatusResponse>();
            apiResponse = SwiteIntWebApiHelper.SwiteIntWebApiExecute(authResult =>
            {
                var apiRequest = new SwiteApiRequest<GetStatusRequest>
                {
                    AuthToken = authResult.AccessToken
                };

                return new SwiteWebApiCaller(SwiteWebApiType.SwiteInt)
                 .CallEncodedWebApiGet<GetStatusResponse>(
                        apiRequest, "status", new Dictionary<string, string>
                        {
                            {"Login", login},
                            {"Domain", domainName}
                        });
            });
            return apiResponse;
        }
    }
}
