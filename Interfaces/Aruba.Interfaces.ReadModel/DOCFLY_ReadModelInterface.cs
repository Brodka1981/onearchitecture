using Aruba.Interfaces.Common;
using Aruba.MessageBrokerSystem.Entities;
using Newtonsoft.Json.Linq;
using System;
using System.Configuration;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using Aruba.Business.ReadModel;
using Newtonsoft.Json;
using System.Text;

namespace Aruba.Interfaces.ReadModel
{
    public class DOCFLY_ReadModelInterface : ModelInterfaceBase
    {
        private static readonly string ApiUrl = ConfigurationManager.AppSettings["CustomerDocument.DocFly.ApiUrl"];
        private static readonly int? RequestTimeoutSec = ConfigurationManager.AppSettings["CustomerDocument.DocFly.RequestTimeoutSec"].ToIntNull();
        private static readonly string ServiceUsername = ConfigurationManager.AppSettings["CustomerDocument.DocFly.ServiceUsername"];
        private static readonly string ServicePassword = ConfigurationManager.AppSettings["CustomerDocument.DocFly.ServicePassword"];
        private static readonly string Owner = ConfigurationManager.AppSettings["CustomerDocument.DocFly.Owner"];

        private string accessToken = null;

        public DOCFLY_ReadModelInterface(UserContext userContext)
            : base(userContext)
        {
        }

        public ConservationDocumentPDD DownloadPDD(string nodeRef)
        {
            Authenticate();

            var request = new HttpRequestMessage(HttpMethod.Get, $"{ApiUrl}/api/distribute?ticket={accessToken}&nodeRef={nodeRef}");

            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    DocFlyResult docFlyResult = ParseResponse(response.Content, ParseState);
                    if (docFlyResult.ResponseStatus == DocFlyResponseStatus.Error)
                        throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_CONSERVATION_AUTHENTICATION_FAILED.AddPar(docFlyResult.ErrorMessage, docFlyResult.RawContent));

                    return Map(response.Content);
                }
            }
        }

        public ConservationDocumentStateInfo GetStateByPda(string pdaName)
        {
            Authenticate();

            var request = new HttpRequestMessage(HttpMethod.Get, $"{ApiUrl}/api/getNamedPdaInfo?ticket={accessToken}&prod={ServiceUsername}&arch={Owner}&pda={pdaName}");

            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    DocFlyResult docFlyResult = ParseResponse(response.Content, ParseState);
                    if (docFlyResult.ResponseStatus == DocFlyResponseStatus.Error)
                        throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_CONSERVATION_AUTHENTICATION_FAILED.AddPar(docFlyResult.ErrorMessage, docFlyResult.RawContent));
                    if (docFlyResult.ResponseStatus == DocFlyResponseStatus.Unknown)
                        return null;
                    return Map(docFlyResult);
                }
            }
        }

        private void Authenticate()
        {
            if (!string.IsNullOrEmpty(accessToken))
                return;

            var requestBody = new JObject
            {
                { "username", ServiceUsername },
                { "password", ServicePassword },
                { "options", "ticketOnly" }
            };

            string serializedBody = JsonConvert.SerializeObject(requestBody);

            var request = new HttpRequestMessage(HttpMethod.Post, $"{ApiUrl}/api/signin")
            {
                Content = new StringContent(serializedBody, Encoding.UTF8, "application/json")
            };


            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    DocFlyResult apiResult = ParseResponse(response.Content, ParseAuthentication);
                    if (apiResult.ResponseStatus == DocFlyResponseStatus.Success)
                        accessToken = (string)apiResult.Data["token"];
                    else
                    {
                        accessToken = null;
                        throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_CONSERVATION_AUTHENTICATION_FAILED.AddPar(apiResult.ErrorMessage, apiResult.RawContent));
                    }
                }
            }
        }

        private HttpResponseMessage SendRequest(HttpRequestMessage request)
        {
            HttpResponseMessage response;

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                if (RequestTimeoutSec.HasValue)
                {
                    client.Timeout = TimeSpan.FromSeconds(RequestTimeoutSec.Value);
                }

                try
                {
                    response = client.SendAsync(request).GetAwaiter().GetResult();
                }
                catch (Exception ex)
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_PROCESSING_ACSREQUESTFAILURE.AddPar(request.Method), ex);
                }
            }

            return response;
        }

        private DocFlyResult ParseResponse(HttpContent content, Action<DocFlyResult> parseMethod)
        {
            DocFlyResult docFlyResult = new DocFlyResult
            {
                ResponseStatus = DocFlyResponseStatus.Unknown
            };

            try
            {
                docFlyResult.RawContent = content.ReadAsStringAsync().GetAwaiter().GetResult();
            }
            catch
            {
                docFlyResult.RawContent = string.Empty;
            }

            var response = new JObject();
            if (!string.IsNullOrWhiteSpace(docFlyResult.RawContent))
            {
                try
                {
                    if (content.Headers.ContentType.MediaType == "application/json")
                        parseMethod(docFlyResult);
                    else if (content.Headers.ContentType.MediaType == "application/zip")
                    {
                        docFlyResult.ResponseStatus = DocFlyResponseStatus.Success;
                    }
                }
                catch
                {
                    // do nothing...
                }
            }

            return docFlyResult;
        }

        private void ParseAuthentication(DocFlyResult docFlyResult)
        {
            var response = JObject.Parse(docFlyResult.RawContent);
            docFlyResult.ResponseStatus = ParseDocFlyStatus((string)response["status"]);
            if (docFlyResult.ResponseStatus == DocFlyResponseStatus.Error)
                docFlyResult.ErrorMessage = (string)response["message"];
            if (docFlyResult.ResponseStatus == DocFlyResponseStatus.Success)
                docFlyResult.Data = response["data"];
        }

        private void ParseState(DocFlyResult docFlyResult)
        {
            var response = JObject.Parse(docFlyResult.RawContent);
            if (!string.IsNullOrEmpty((string)response["errortype"]))
            {
                docFlyResult.ResponseStatus = DocFlyResponseStatus.Error;
                docFlyResult.ErrorMessage = (string)response["error"];
            }
            else if (response["pdaInfo"] != null)
            {
                docFlyResult.ResponseStatus = DocFlyResponseStatus.Success;
                docFlyResult.Data = response["pdaInfo"];
            }
        }

        private ConservationDocumentStateInfo Map(DocFlyResult docFlyResult)
        {
            return new ConservationDocumentStateInfo
            {
                Status = (string)docFlyResult.Data["stato"],
                ConservationDate = new DateTime((long)docFlyResult.Data["dataConservazione"]),
                PaymentDate = new DateTime((long)docFlyResult.Data["dataVersamento"]),
                PdaNoderef = (string)docFlyResult.Data["pdaNoderef"],
                PdaName = (string)docFlyResult.Data["pdaName"]
            };
        }

        private ConservationDocumentPDD Map(HttpContent httpContent)
        {
            return new ConservationDocumentPDD
            {
                FileName = httpContent.Headers.ContentDisposition.FileName,
                Content = new SecureBinary(httpContent.ReadAsByteArrayAsync().GetAwaiter().GetResult())
            };
        }

        private DocFlyResponseStatus ParseDocFlyStatus(string stringStatus)
        {
            if (string.IsNullOrEmpty(stringStatus))
                return DocFlyResponseStatus.Unknown;

            switch (stringStatus.ToLower())
            {
                case DocFlyConsts.StatusSuccess:
                    return DocFlyResponseStatus.Success;

                case DocFlyConsts.StatusError:
                    return DocFlyResponseStatus.Error;

                default:
                    return DocFlyResponseStatus.Unknown;
            }
        }

        private class DocFlyConsts
        {
            internal const string StatusSuccess = "success";
            internal const string StatusError = "error";
        }
    }

    internal enum DocFlyResponseStatus
    {
        Success = 1,
        Error = 2,
        Unknown = 3
    }

    internal class DocFlyResult
    {
        public string RawContent { get; set; }
        public JToken Data { get; set; }
        public string ErrorMessage { get; set; }
        public DocFlyResponseStatus ResponseStatus { get; set; }
    }
}