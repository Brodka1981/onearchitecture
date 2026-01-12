using Aruba.Business.ReadModel;
using Aruba.ServiceReferences;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Web;

namespace Aruba.Interfaces.Helpers
{
    public class DocFlyGenericProcessingHelper
    {
        private string ApiUrl;
        private int? RequestTimeoutSec;
        private string ServiceUsername;
        private string ServicePassword;
        private string Owner;
        private string Prod;

        private string accessToken = null;

        public DocFlyGenericProcessingHelper(string apiUrl, int? requestTimeoutSec, string serviceUsername, string servicePassword, string owner, string prod)
        {
            this.ApiUrl = apiUrl;
            this.RequestTimeoutSec = requestTimeoutSec;
            this.ServiceUsername = serviceUsername;
            this.ServicePassword = servicePassword;
            this.Owner = owner;
            this.Prod = prod;
            ServiceManager.SetApplicationTls();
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
                    DocFlyGenericResult docFlyResult = ParseResponse(response.Content, ParseState);
                    if (docFlyResult.ResponseStatus == DocFlyGenericResponseStatus.Error)
                        throw new Exception(string.Format("Authentication Failed {0} {1}", docFlyResult.ErrorMessage, docFlyResult.RawContent));

                    return Map(response.Content);
                }
            }
        }

        public byte[] DownloadDocument(string docNodeRef)
        {
            Authenticate();

            byte[] response = new System.Net.WebClient().DownloadData($"{ApiUrl}/api/downloadFile?ticket={accessToken}&nodeRef={docNodeRef}");
            return response;
        }

        private ConservationDocumentPDD Map(HttpContent httpContent)
        {
            return new ConservationDocumentPDD
            {
                FileName = httpContent.Headers.ContentDisposition.FileName,
                Content = new SecureBinary(httpContent.ReadAsByteArrayAsync().GetAwaiter().GetResult())
            };
        }

        private ConservationDocumentStateInfo Map(DocFlyGenericResult docFlyResult)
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

        public ConservationDocumentStateInfo GetStateByPda(string pdaName)
        {
            Authenticate();

            var request = new HttpRequestMessage(HttpMethod.Get, $"{ApiUrl}/api/getNamedPdaInfo?ticket={accessToken}&prod={Prod}&arch={Owner}&pda={pdaName}");

            using (request)
            {
                HttpResponseMessage response = SendRequest(request);

                using (response)
                {
                    DocFlyGetNamedPdaInfoResponse docFlyGetNamedPdaInfoResponse = JsonConvert.DeserializeObject<DocFlyGetNamedPdaInfoResponse>(response.Content.ReadAsStringAsync().Result);
                    if (string.IsNullOrWhiteSpace(docFlyGetNamedPdaInfoResponse.error))
                    {
                        return new ConservationDocumentStateInfo()
                        {
                            ConservationDate = new DateTime((long)docFlyGetNamedPdaInfoResponse.pdaInfo.dataConservazione),
                            PaymentDate = new DateTime((long)docFlyGetNamedPdaInfoResponse.pdaInfo.dataVersamento),
                            PdaName = docFlyGetNamedPdaInfoResponse.pdaInfo.pdaName,
                            PdaNoderef = docFlyGetNamedPdaInfoResponse.pdaInfo.pdaNoderef,
                            Status = docFlyGetNamedPdaInfoResponse.pdaInfo.stato
                        };
                    }
                    else
                    {
                        return new ConservationDocumentStateInfo()
                        {
                            ConservationDate = new DateTime(),
                            PaymentDate = new DateTime(),
                            PdaName = null,
                            PdaNoderef = null,
                            Status = null,
                            ErrorLog = "Error: " + docFlyGetNamedPdaInfoResponse.error + "-- Response.Result: "+response.Content.ReadAsStringAsync().Result + " --- Response.StatausCode: "+response.StatusCode +" ---- Response.Content: "+response.Content
                        };
                    }
                }
            }

            return null;
        }

        public ConservationDocumentInfoWithLog GetDocumentsByPda(string pdaName)
        {
            var pdaState = GetStateByPda(pdaName);
            ConservationDocumentInfoWithLog conservationDocumentInfoWithLog = new ConservationDocumentInfoWithLog();
            conservationDocumentInfoWithLog.listConservationDocumentInfo = new List<ConservationDocumentInfo>();
            if (pdaState.ErrorLog != null && pdaState.ErrorLog != string.Empty)
                conservationDocumentInfoWithLog.LogError = pdaState.ErrorLog;

            if (pdaState != null && pdaState.Status == "conservato")
            {
                var requestViewRepository = new HttpRequestMessage(HttpMethod.Post, $"{ApiUrl}/api/viewRepository?ticket={accessToken}&nodeRef={pdaState.PdaNoderef}&page=0");

                using (requestViewRepository)
                {
                    HttpResponseMessage response = SendRequest(requestViewRepository);
                    using (response)
                    {
                        DocFlyViewRepositoryResponse docFlyViewRepositoryResponse = JsonConvert.DeserializeObject<DocFlyViewRepositoryResponse>(response.Content.ReadAsStringAsync().Result);
                        if (docFlyViewRepositoryResponse.status == "success")
                        {
                            conservationDocumentInfoWithLog.listConservationDocumentInfo = docFlyViewRepositoryResponse.data.children.Select(c => new ConservationDocumentInfo()
                            {
                                FileName = c.title,
                                DocNodeRef = c.nodeRef
                            }).ToList();
                        }
                        else{
                            conservationDocumentInfoWithLog.LogError = " -- docFlyViewRepo status: "+ docFlyViewRepositoryResponse.status + " --- docFlyViewRepositoryResponse.Data: "+ docFlyViewRepositoryResponse.data.ToString()+ " --- Response: "+ response.Content.ReadAsStringAsync().Result;
                        }

                    }
                }
            }
            return conservationDocumentInfoWithLog;
        }

        private void ParseState(DocFlyGenericResult docFlyResult)
        {
            var response = JObject.Parse(docFlyResult.RawContent);
            if (!string.IsNullOrEmpty((string)response["errortype"]))
            {
                docFlyResult.ResponseStatus = DocFlyGenericResponseStatus.Error;
                docFlyResult.ErrorMessage = (string)response["error"];
            }
            else if (response["pdaInfo"] != null)
            {
                docFlyResult.ResponseStatus = DocFlyGenericResponseStatus.Success;
                docFlyResult.Data = response["pdaInfo"];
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
                {"options", "ticketOnly"  }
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
                    DocFlyGenericResult apiResult = ParseResponse(response.Content, ParseAuthentication);
                    if (apiResult.ResponseStatus == DocFlyGenericResponseStatus.Success)
                        accessToken = (string)apiResult.Data["token"];
                    else
                    {
                        accessToken = null;
                        //throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_CONSERVATION_AUTHENTICATION_FAILED.AddPar(apiResult.ErrorMessage, apiResult.RawContent));
                    }
                }
            }
        }

        public DocFlyGenericResult UploadDocument(string pdaName, string fileName, byte[] fileData)
        {
            Authenticate();
            var request = new HttpRequestMessage(HttpMethod.Post, $"{ApiUrl}/api/uploadQueue?ticket={accessToken}&owner={HttpUtility.UrlEncode(Owner)}&destination={HttpUtility.UrlEncode(pdaName)}");

            //var request = new HttpRequestMessage(HttpMethod.Post, $"{ApiUrl}/api/uploadQueue?username={HttpUtility.UrlEncode(ServiceUsername)}&password={HttpUtility.UrlEncode(ServicePassword)}&owner={HttpUtility.UrlEncode(Owner)}&destination={HttpUtility.UrlEncode(pdaName)}");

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

                if (RequestTimeoutSec.HasValue)
                {
                    client.Timeout = TimeSpan.FromSeconds(RequestTimeoutSec.Value);
                }

                response = client.SendAsync(request).GetAwaiter().GetResult();
            }

            return response;
        }

        private DocFlyGenericResult ParseResponse(HttpContent content, Action<DocFlyGenericResult> parseMethod)
        {
            DocFlyGenericResult docFlyResult = new DocFlyGenericResult
            {
                ResponseStatus = DocFlyGenericResponseStatus.Unknown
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
        private void ParseAuthentication(DocFlyGenericResult docFlyResult)
        {
            var response = JObject.Parse(docFlyResult.RawContent);
            docFlyResult.ResponseStatus = ParseDocFlyStatus((string)response["status"]);
            if (docFlyResult.ResponseStatus == DocFlyGenericResponseStatus.Error)
                docFlyResult.ErrorMessage = (string)response["message"];
            if (docFlyResult.ResponseStatus == DocFlyGenericResponseStatus.Success)
                docFlyResult.Data = response["data"];
        }

        private void ParseUpload(DocFlyGenericResult docFlyResult)
        {
            var response = JObject.Parse(docFlyResult.RawContent);
            docFlyResult.ResponseStatus = ParseDocFlyStatus((string)response["status"]);
            if (docFlyResult.ResponseStatus == DocFlyGenericResponseStatus.Error)
                docFlyResult.ErrorMessage = (string)response["message"];
            if (docFlyResult.ResponseStatus == DocFlyGenericResponseStatus.Success)
                docFlyResult.Data = response["data"];
        }

        private DocFlyGenericResponseStatus ParseDocFlyStatus(string stringStatus)
        {
            if (string.IsNullOrEmpty(stringStatus))
                return DocFlyGenericResponseStatus.Unknown;

            switch (stringStatus.ToLower())
            {
                case DocFlyGenericConsts.StatusSuccess:
                    return DocFlyGenericResponseStatus.Success;
                case DocFlyGenericConsts.StatusError:
                    return DocFlyGenericResponseStatus.Error;
                default:
                    return DocFlyGenericResponseStatus.Unknown;
            }

        }
    }

    public enum DocFlyGenericResponseStatus
    {
        Success = 1,
        Error = 2,
        Unknown = 3
    }

    public class DocFlyGenericConsts
    {
        internal const string StatusSuccess = "success";
        internal const string StatusError = "error";
    }
    public class DocFlyGenericResult
    {
        public string RawContent { get; set; }
        public JToken Data { get; set; }
        public string ErrorMessage { get; set; }
        public DocFlyGenericResponseStatus ResponseStatus { get; set; }
    }


}