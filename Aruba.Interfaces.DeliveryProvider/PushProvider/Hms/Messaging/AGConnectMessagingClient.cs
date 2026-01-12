/* Copyright 2018, Google Inc. All rights reserved.
 * 
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 * 
 *   http://www.apache.org/licenses/LICENSE-2.0
 * 
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 * 
 * 2019.12.27-Changed implement
 */

using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Net;
using System.Text;
using System.Collections.Generic;
using AGConnectAdmin.Auth;
using System.Linq;
using Aruba.Business.Notifications.Model.DeliveryProvider;

namespace Aruba.Interfaces.DeliveryProvider.PushProvider.HMS
{
    /// <summary>
    /// A client for making authorized HTTP calls to the HCM backend service. Handles request
    /// serialization, response parsing, and HTTP error handling.
    /// </summary>
    internal sealed class AGConnectMessagingClient : IDisposable
    {
        private const string SUCCESS_CODE = "80000000";
        private TokenResponse TokenResponse { get; set; }

        private Task<string> _AccessTokenTask;
        private object _AccessTokenTaskLock = new object();

        public AGConnectMessagingClient(HMSServiceAccountKeyDetails options)
        {
            Options = options;
            HttpClient = new HttpClient();
        }

        public HMSServiceAccountKeyDetails Options { get; }
        public HttpClient HttpClient { get; private set; }

        /// <summary>
        /// Sends a message to the AGC service for delivery. The message gets validated both by
        /// the Admin SDK, and the remote AGC service. A successful return value indicates
        /// that the message has been successfully sent to AGC, where it has been accepted by the
        /// AGC service.
        /// </summary>
        /// <returns>A task that completes with a message ID string, which represents
        /// successful handoff to AGC.</returns>
        /// <exception cref="ArgumentNullException">If the payload argument is null.</exception>
        /// <exception cref="AGConnectException">If an error occurs while sending the
        /// message.</exception>
        /// <param name="jsonContent">The message to be sent. Must not be null and in json format.</param>
        public async Task<SingleMessageResponse> SendAsync(string jsonContent)
        {
            if (string.IsNullOrWhiteSpace(jsonContent))
                throw new ArgumentNullException(nameof(jsonContent));

            string jsonResponse = await Call(Options.GetSendMessageUri(), jsonContent);
            return CreateResponse<SingleMessageResponse>(jsonResponse);
        }

        private T CreateResponse<T>(string jsonResponse) where T : SingleMessageResponse
        {
            var resp = NewtonsoftJsonSerializer.Instance.Deserialize<T>(jsonResponse);
            resp.RawResponse = jsonResponse;
            return resp;
        }

        /// <summary>
        /// Subscribes a list of registration tokens to a topic.
        /// </summary>
        /// <param name="registrationTokens">A list of registration tokens to subscribe.</param>
        /// <param name="topic">The topic name to subscribe to.</param>
        /// <returns>A task that completes with a <see cref="TopicManagementResponse"/>, giving details about the topic subscription operations.</returns>
        public async Task<TopicManagementResponse> SubscribeToTopicAsync(IEnumerable<string> registrationTokens, string topic)
        {
            string jsonContent = ValidateAndCreateJsonContent(registrationTokens, topic);
            string jsonResponse = await Call(Options.GetSubscribeTopicUri(), jsonContent);
            return CreateResponse<TopicManagementResponse>(jsonResponse);
        }

        /// <summary>
        /// Unsubscribes a list of registration tokens from a topic.
        /// </summary>
        /// <param name="registrationTokens">A list of registration tokens to unsubscribe.</param>
        /// <param name="topic">The topic name to unsubscribe from.</param>
        /// <returns>A task that completes with a <see cref="TopicManagementResponse"/>, giving details about the topic unsubscription operations.</returns>
        public async Task<TopicManagementResponse> UnsubscribeFromTopicAsync(IEnumerable<string> registrationTokens, string topic)
        {
            string jsonContent = ValidateAndCreateJsonContent(registrationTokens, topic);
            string jsonResponse = await Call(Options.GetUnsubscribeTopicUri(), jsonContent);
            return CreateResponse<TopicManagementResponse>(jsonResponse);
        }

        private static string ValidateAndCreateJsonContent(IEnumerable<string> registrationTokens, string topic)
        {
            Validate(registrationTokens, topic);

            var body = new TopicManagementRequest()
            {
                Topic = topic,
                Tokens = new List<string>(registrationTokens)
            };
            string jsonContent = NewtonsoftJsonSerializer.Instance.Serialize(body);

            return jsonContent;
        }

        private static void Validate(IEnumerable<string> registrationTokens, string topic)
        {
            if (string.IsNullOrWhiteSpace(topic))
                throw new ArgumentNullException(nameof(topic));

            if (registrationTokens == null)
                throw new ArgumentNullException(nameof(registrationTokens));

            if (registrationTokens.Count() == 0)
                throw new ArgumentException("Registration tokens can not be empty");

            if (registrationTokens.Count() > 1000)
                throw new ArgumentException("Registration token list must not contain more than 1000 tokens");
        }


        public async Task<string> Call(Uri requestUri, string payload)
        {
            try
            {
                var accessToken = await GetAccessTokenAsync().ConfigureAwait(false);
                var content = new StringContent(payload, Encoding.UTF8, "application/json");
                var request = new HttpRequestMessage()
                {
                    Method = HttpMethod.Post,
                    RequestUri = requestUri,
                    Content = content,
                };

                request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

                HttpResponseMessage response = await HttpClient.SendAsync(request).ConfigureAwait(false);

                if (response.StatusCode != HttpStatusCode.OK)
                {
                    var error = $"Response status code does not indicate success: {response.StatusCode}";
                    throw new AGConnectException(error);
                }
                string json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                return json;

            }
            catch (HttpRequestException e)
            {
                throw new AGConnectException("Error while calling the AGC messaging service.", e);
            }
        }

        private void SetTokenResponse(TokenResponse tokenResponse)
        {

        }

        private async Task<string> GetAccessTokenAsync()
        {
            string accessToken = TokenResponse?.GetValidAccessToken();
            if (string.IsNullOrEmpty(accessToken))
            {
                lock (_AccessTokenTaskLock)
                {
                    if (_AccessTokenTask == null)
                        _AccessTokenTask = RequestAccessTokenAsync();
                }

                accessToken = await _AccessTokenTask.ConfigureAwait(false);

                lock (_AccessTokenTaskLock)
                {
                    _AccessTokenTask = null;
                }
            }

            if (string.IsNullOrEmpty(accessToken))
            {
                var error = "AccessToken is null or empty";
                throw new AGConnectException(error);
            }

            return accessToken;
        }

        private async Task<string> RequestAccessTokenAsync()
        {
            string content = string.Format("grant_type=client_credentials&client_secret={0}&client_id={1}", Options.ClientSecret, Options.ClientId);
            var request = new HttpRequestMessage()
            {
                Method = HttpMethod.Post,
                RequestUri = new Uri(Options.LoginUri),
                Content = new StringContent(content),
            };
            request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");
            var response = await HttpClient.SendAsync(request).ConfigureAwait(false);
            if (response.StatusCode != HttpStatusCode.OK)
            {
                var error = $"Response status code does not indicate success: {response.StatusCode}";
                throw new AGConnectException(error);
            }

            string json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            TokenResponse parsed = JsonConvert.DeserializeObject<TokenResponse>(json);
            switch (parsed.Error)
            {
                case 1101:
                    throw new AGConnectException("Get access token failed: invalid request");
                case 1102:
                    throw new AGConnectException("Get access token failed: missing required param");
                case 1104:
                    throw new AGConnectException("Get access token failed: unsupported response type");
                case 1105:
                    throw new AGConnectException("Get access token failed: unsupported grant type");
                case 1107:
                    throw new AGConnectException("Get access token failed: access denied");
                case 1201:
                    throw new AGConnectException("Get access token failed: invalid ticket");
                case 1202:
                    throw new AGConnectException("Get access token failed: invalid sso_st");
                default:
                    break;
            }

            var token = parsed.GetValidAccessToken();
            if (string.IsNullOrEmpty(token))
            {
                var error = "AccessToken return by AGC is null or empty";
                throw new AGConnectException(error);
            }

            TokenResponse = parsed;
            return token;
        }

        #region IDisposable Support

        private bool _DisposedValue;
        private void Dispose(bool disposing)
        {
            if (!_DisposedValue)
            {
                if (disposing)
                {
                    if (HttpClient != null)
                    {
                        HttpClient.Dispose();
                        HttpClient = null;
                    }

                }
                _DisposedValue = true;
            }
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        #endregion

    }
}
