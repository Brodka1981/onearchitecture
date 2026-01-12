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
using Aruba.Business.DTO.CONNECTIVITY.MessageNet;

namespace Aruba.Interfaces.Connectivity.MessageNet
{
    public class ApiClient
    {
        private const string JsonMimeType = "application/json";
        private const string CsvMimeType = "text/comma-separated-values";

        private static readonly string ApiUrl = ConfigurationManager.AppSettings["Fiber.Voice.MessageNetApiUrl"];
        private static readonly int? RequestTimeoutSec = ConfigurationManager.AppSettings["Fiber.Voice.RequestTimeoutSec"].ToIntNull();

        private static readonly string Username = ConfigurationManager.AppSettings["Fiber.Voice.MessageNetUsername"];
        private static readonly string Password = ConfigurationManager.AppSettings["Fiber.Voice.MessageNetPassword"];

        public ApiClient()
        {
        }

        public ApiResult<TResponse> SubmitForm<TResponse>(string[] routes, List<KeyValuePair<string, string>> formFields, IEnumerable<FormAttachment> files = null)
        {
            var result = new ApiResult<TResponse>();

            using (var request = CreateRequest(HttpMethod.Post, routes, null))
            {
                PrepareRequestForm(request, formFields, files);
                ApiClientSerializer.SerializeRequest(result, request);

                SendAndParseResponse(request, result);

                request.Content.Dispose();
            }

            return result;
        }

        public ApiResult<string> SubmitFormCsv(string[] routes, List<KeyValuePair<string, string>> formFields)
        {
            var result = new ApiResult<string>();

            using (var request = CreateRequest(HttpMethod.Post, routes, null))
            {
                PrepareRequestForm(request, formFields);
                ApiClientSerializer.SerializeRequest(result, request);

                SendAndParseResponse(request, result, accept: CsvMimeType);
            }

            return result;
        }

        private HttpRequestMessage CreateRequest(HttpMethod method, string[] routes, IEnumerable<KeyValuePair<string, object>> queryStrings)
        {
            var route = string.Join("/", routes);

            string query = "";
            if (queryStrings != null && queryStrings.Any())
                query = "?" + string.Join("&", queryStrings.Select(q => $"{q.Key}={q.Value}"));

            return new HttpRequestMessage(method, $"{ApiUrl}/{route}{query}");
        }

        private void PrepareRequestForm(HttpRequestMessage request, List<KeyValuePair<string, string>> formFields, IEnumerable<FormAttachment> files = null)
        {
            formFields.Add(new KeyValuePair<string, string>(CommonFormKeyNames.AuthReseller, Username));
            formFields.Add(new KeyValuePair<string, string>(CommonFormKeyNames.AuthPassword, Password));

            var multiPartContent = new MultipartFormDataContent();

            foreach (var field in formFields)
            {
                var sc = new StringContent(field.Value ?? "");

                multiPartContent.Add(sc, field.Key);
            }

            if (files != null)
            {
                foreach (var file in files)
                {
                    var byteArrayContent = new ByteArrayContent(file.Content);
                    var name = Path.GetFileNameWithoutExtension(file.FileName);
                    multiPartContent.Add(byteArrayContent, name, file.FileName);
                }
            }

            request.Content = multiPartContent;
        }

        private void SendAndParseResponse<TResponse>(HttpRequestMessage request, ApiResult<TResponse> result, string accept = JsonMimeType)
        {
            if (!ServicePointManager.SecurityProtocol.HasFlag(SecurityProtocolType.Tls12))
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(accept));

                if (RequestTimeoutSec.HasValue)
                    client.Timeout = TimeSpan.FromSeconds(RequestTimeoutSec.Value);

                try
                {
                    using (var response = client.SendAsync(request).GetAwaiter().GetResult())
                    {
                        ParseResponse(result, response);
                    }
                }
                catch (Exception ex)
                {
                    result.IsSuccess = false;
                    result.FaultMessage = $"Error calling API{Environment.NewLine}{ex}";
                }
            }
        }

        private void ParseResponse<TResponse>(ApiResult<TResponse> result, HttpResponseMessage response)
        {
            ApiClientSerializer.SerializeResponse(result, response);

            result.ResponseContent = default(TResponse);
            result.ResponseStatus = response.StatusCode;

            if (!result.IsSuccess)
                return;

            result.IsSuccess = response.IsSuccessStatusCode;

            try
            {
                var contentType = response.Content.Headers.ContentType.MediaType;

                if (!contentType.Equals(JsonMimeType, StringComparison.CurrentCultureIgnoreCase))
                    return;

                // MessageNet handles error returning HTTP/200 with body: {"description":"Internal Error","error":500}
                var responseToken = JToken.Parse(result.ResponseContentRaw);
                var errorDescription = responseToken.Value<string>("description");
                var errorCode = responseToken.Value<string>("error");
                if (errorDescription != null && errorCode != null)
                {
                    result.IsSuccess = false;
                    result.ErrorCode = errorCode;
                    result.ErrorDescription = errorDescription;
                }

                result.ResponseContent = responseToken.ToObject<TResponse>();

                if (result.IsSuccess)
                    result.ResponseContentPretty = responseToken.ToString(Formatting.Indented);
                else
                    result.ResponseContentPretty = result.ResponseContentRaw;
            }
            catch (Exception ex)
            {
                result.IsSuccess = false;
                result.FaultMessage = $"Error parsing Json content{Environment.NewLine}{ex}";
            }
        }
    }
}
