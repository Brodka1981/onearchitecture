using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Web;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.CustomerDocument
{
    class DocFlyProcessingHelper
    {
        private static readonly string ApiUrl = ConfigurationManager.AppSettings["CustomerDocument.DocFly.ApiUrl"];

        private static readonly int? RequestTimeoutSec = ConfigurationManager.AppSettings["CustomerDocument.DocFly.RequestTimeoutSec"].ToIntNull();

        private static readonly string ServiceUsername = ConfigurationManager.AppSettings["CustomerDocument.DocFly.ServiceUsername"];
        private static readonly string ServicePassword = ConfigurationManager.AppSettings["CustomerDocument.DocFly.ServicePassword"];
        private static readonly string Owner = ConfigurationManager.AppSettings["CustomerDocument.DocFly.Owner"];

        private string accessToken = null;

        public DocFlyProcessingHelper()
        {

        }

        public DocFlyResult UploadDocument(string pdaName, string fileName, byte[] fileData)
        {
            Authenticate();

            var request = new HttpRequestMessage(HttpMethod.Post, $"{ApiUrl}/api/uploadQueue?ticket={accessToken}&owner={HttpUtility.UrlEncode(Owner)}&destination={HttpUtility.UrlEncode(pdaName)}");

            var form = new MultipartFormDataContent();
            form.Add(new ByteArrayContent(fileData), "filedata", "filedata");
            form.Add(new StringContent(fileName), "filename");

            request.Content = form;
            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    return ParseResponse(response.Content, ParseUpload);
                }
            }
        }

        private HttpResponseMessage SendRequest(HttpRequestMessage request)
        {
            HttpResponseMessage response;

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                //client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("multipart/form-data"));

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

        private void ParseAuthentication(DocFlyResult docFlyResult)
        {
            var response = JObject.Parse(docFlyResult.RawContent);
            docFlyResult.ResponseStatus = ParseDocFlyStatus((string)response["status"]);
            if (docFlyResult.ResponseStatus == DocFlyResponseStatus.Error)
                docFlyResult.ErrorMessage = (string)response["message"];
            if (docFlyResult.ResponseStatus == DocFlyResponseStatus.Success)
                docFlyResult.Data = response["data"];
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
                    parseMethod(docFlyResult);
                }
                catch
                {
                    // do nothing...
                }
            }

            return docFlyResult;
        }

        private void ParseUpload(DocFlyResult docFlyResult)
        {
            var response = JObject.Parse(docFlyResult.RawContent);
            docFlyResult.ResponseStatus = ParseDocFlyStatus((string)response["status"]);
            if (docFlyResult.ResponseStatus == DocFlyResponseStatus.Error)
                docFlyResult.ErrorMessage = (string)response["message"];
            if (docFlyResult.ResponseStatus == DocFlyResponseStatus.Success)
                docFlyResult.Data = response["data"];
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
    }

    enum DocFlyResponseStatus
    {
        Success = 1,
        Error = 2,
        Unknown = 3
    }

    class DocFlyConsts
    {
        internal const string StatusSuccess = "success";
        internal const string StatusError = "error";
    }
    class DocFlyResult
    {
        public string RawContent { get; set; }
        public JToken Data { get; set; }
        public string ErrorMessage { get; set; }
        public DocFlyResponseStatus ResponseStatus { get; set; }
    }
}