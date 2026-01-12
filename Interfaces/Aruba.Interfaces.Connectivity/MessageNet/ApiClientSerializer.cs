using System;
using System.Linq;
using System.Net.Http;
using System.Text;

namespace Aruba.Interfaces.Connectivity.MessageNet
{
    public class ApiClientSerializer
    {
        private const string MaskedValue = "****";

        /*
        Method: POST
        RequestUri: http://mockedservices.aruba.it:8801/Olo2olo/api/v1/create-migration-code
        Version: 1.1

        Headers:
        Accept: application/json
        Authorization: [redacted]
        Content-Type: application/json; charset=utf-8
        Content-Length: 34


        Body:
        {"cor":"X1645097234X","cos":"OFA"}
        */

        public static void SerializeRequest<TResponse>(ApiResult<TResponse> result, HttpRequestMessage httpRequestMessage)
        {
            var requestRawBuilder = new StringBuilder();

            requestRawBuilder.AppendLine($"Method: {httpRequestMessage.Method}");
            requestRawBuilder.AppendLine($"RequestUri: {httpRequestMessage.RequestUri}");
            requestRawBuilder.AppendLine($"Version: {httpRequestMessage.Version.Major}.{httpRequestMessage.Version.Major}");
            requestRawBuilder.AppendLine();
            requestRawBuilder.AppendLine("Headers");

            foreach (var header in httpRequestMessage.Headers)
            {
                requestRawBuilder.AppendLine($"{header.Key}: {header.Value}");
            }

            requestRawBuilder.AppendLine();
            requestRawBuilder.AppendLine("Body");

            var bodyRaw = httpRequestMessage.Content.ReadAsStringAsync().GetAwaiter().GetResult();
            var bodyMasked = MaskSensitiveInformation(bodyRaw, httpRequestMessage.Content);

            requestRawBuilder.AppendLine(bodyMasked);

            result.RequestRawMasked = requestRawBuilder.ToString();
            result.RequestContentMasked = bodyMasked;
        }

        public static void SerializeResponse<TResponse>(ApiResult<TResponse> result, HttpResponseMessage httpResponseMessage)
        {
            var responseRawBuilder = new StringBuilder();

            responseRawBuilder.AppendLine($"StatusCode: {(int)httpResponseMessage.StatusCode}");
            responseRawBuilder.AppendLine($"ReasonPhrase: {httpResponseMessage.ReasonPhrase}");
            responseRawBuilder.AppendLine($"Version: {httpResponseMessage.Version.Major}.{httpResponseMessage.Version.Major}");
            responseRawBuilder.AppendLine();
            responseRawBuilder.AppendLine("Headers");

            foreach (var header in httpResponseMessage.Headers)
            {
                if (header.Value == null)
                    responseRawBuilder.AppendLine($"{header.Key}: <null>");
                else
                    responseRawBuilder.AppendLine($"{header.Key}: {string.Join(", ", header.Value)}");
            }

            responseRawBuilder.AppendLine();
            responseRawBuilder.AppendLine("Body");

            string bodyRaw;
            try
            {
                bodyRaw = httpResponseMessage.Content.ReadAsStringAsync().GetAwaiter().GetResult();

                result.IsSuccess = true;
            }
            catch (Exception ex)
            {
                result.IsSuccess = false;
                result.FaultMessage = ex.ToString();

                bodyRaw = result.FaultMessage;
            }

            responseRawBuilder.AppendLine(bodyRaw);

            result.ResponseRaw = responseRawBuilder.ToString();
            result.ResponseContentRaw = bodyRaw;
        }

        private static string MaskSensitiveInformation(string request, HttpContent httpContent)
        {
            var tmp = request;

            tmp = ChangeKeyValue(tmp, CommonFormKeyNames.AuthReseller, MaskedValue);
            tmp = ChangeKeyValue(tmp, CommonFormKeyNames.AuthPassword, MaskedValue);

            var multipartFormDataContentData = httpContent as MultipartFormDataContent;
            if (multipartFormDataContentData != null)
            {
                var boundary = GetMultipartBoundary(multipartFormDataContentData);
                if (string.IsNullOrEmpty(boundary))
                    return tmp;

                tmp = ChangeFormData(tmp, boundary, CommonFormKeyNames.AuthReseller, MaskedValue);
                tmp = ChangeFormData(tmp, boundary, CommonFormKeyNames.AuthPassword, MaskedValue);
                tmp = MaskFormFileData(tmp, multipartFormDataContentData, boundary);
            }

            return tmp;
        }
        
        private static string MaskFormFileData(string rawRequest, MultipartFormDataContent multipartFormDataContent, string boundary)
        {
            foreach (var formFileField in multipartFormDataContent.OfType<ByteArrayContent>())
            {
                if (formFileField is StringContent)
                    continue;

                rawRequest = ChangeFormData(rawRequest, boundary, formFileField.Headers.ContentDisposition.Name, MaskedValue);
            }

            return rawRequest;
        }
        
        private static string ChangeKeyValue(string input, string key, string newValue)
        {
            int keyPosition = input.IndexOf($"{key}=");
            if (keyPosition == -1)
                return input;

            keyPosition += key.Length + 1; // =

            int endValuePosition = input.IndexOf("&", keyPosition);
            if (endValuePosition == -1)
                endValuePosition = input.Length;

            return $"{input.Substring(0, keyPosition)}{newValue}{input.Substring(endValuePosition)}";
        }

        private static string GetMultipartBoundary(MultipartFormDataContent multipartFormDataContent)
        {
            if (multipartFormDataContent == null)
                return null;

            var boundary = multipartFormDataContent.Headers.ContentType.Parameters.FirstOrDefault(x => x.Name == "boundary")?.Value;
            if (string.IsNullOrEmpty(boundary))
                return null;

            return boundary.Replace("\"", string.Empty);
        }
        
        private static string ChangeFormData(string rawRequest, string multipartBoundary, string name, string newValue)
        {
            var stringToFind = $"Content-Disposition: form-data; name={name}";
            int keyPosition = rawRequest.IndexOf(stringToFind);
            if (keyPosition == -1)
                return rawRequest;

            keyPosition += stringToFind.Length;
            keyPosition = rawRequest.IndexOf("\n", keyPosition) + 1;
            keyPosition = rawRequest.IndexOf("\n", keyPosition) + 1;

            int endValuePosition = rawRequest.IndexOf($"--{multipartBoundary}", keyPosition) - 1;
            if (endValuePosition == -1)
                endValuePosition = rawRequest.Length;

            return $"{rawRequest.Substring(0, keyPosition)}{newValue}{rawRequest.Substring(endValuePosition)}";
        }
    }
}
