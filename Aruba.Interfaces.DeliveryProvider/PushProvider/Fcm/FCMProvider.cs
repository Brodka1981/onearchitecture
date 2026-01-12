using Aruba.Business.Notifications.Model.DeliveryProvider;
using Aruba.Interfaces.DeliveryProvider.Entities;
using Aruba.Interfaces.DeliveryProvider.Interfaces;
using Aruba.Interfaces.Notifications.Model.Extensions;
using Aruba.Interfaces.Notifications.Model.XMLParameters;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Net.Http;
using System.Text;

namespace Aruba.Interfaces.DeliveryProvider.PushProvider
{
    //TODO + HMS 
    public class FCMProvider : PushProviderBase
    {
        public string ServiceAccountKey { get; private set; }
        public string ProjectID { get; private set; }
        public string SendUrl { get { return $"https://fcm.googleapis.com/v1/projects/{ProjectID}/messages:send"; } }
        public string ServerKey { get; private set; }
        public FCMProviderConfig FCMConfig { get; set; }

        public FCMProvider(FCMProviderConfig fcmConfig)
        {
            FCMConfig = fcmConfig;
            Initialize();
        }

        private void Initialize()
        {
            if (!FCMConfig.Enabled)
                return;

            ServiceAccountKey = FCMConfig.ServiceAccountKey.GetClearTextValue();
            ServerKey = FCMConfig.ServerKey?.GetClearTextValue();

            var obj = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(ServiceAccountKey);
            ProjectID = obj.project_id;
        }

        private string GetAccessToken()
        {
            var cred = Google.Apis.Auth.OAuth2.GoogleCredential.FromJson(ServiceAccountKey).CreateScoped("https://www.googleapis.com/auth/firebase.messaging");
            var tokenReqTask = cred.UnderlyingCredential.GetAccessTokenForRequestAsync();
            return tokenReqTask.ConfigureAwait(false).GetAwaiter().GetResult();
        }

        public override SendResult Send(string content, PushRecipient recipient)
        {
            var result = new SendResult();
            result.Success = true;

            try
            {
                var payload = JsonConvert.DeserializeObject<JObject>(content);
                if (payload["message"] == null)
                {
                    var newPayload = new JObject();
                    newPayload["message"] = payload;
                    payload = newPayload;
                }
                //TODO + HMS 
                //var recipient = XMLHelper.ParseXml<PushRecipient>(message.Recipient);
                if (recipient.IsTopic())
                {
                    payload["message"]["topic"] = RemoveTopicPrefixIfNeeded(recipient.Value);
                }
                else
                {
                    payload["message"]["token"] = recipient.Value;
                }

                var stringContent = new StringContent(payload.ToString(Formatting.None), Encoding.UTF8, "application/json");

                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("Authorization", $"Bearer {GetAccessToken()}");

                    var postResult = client.PostAsync(SendUrl, stringContent).GetAwaiter().GetResult();
                    var sresult = postResult.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                    try
                    {
                        var resultObj = JsonConvert.DeserializeObject<JObject>(sresult);
                        if (resultObj["error"] != null)
                        {
                            var fcmError = JsonConvert.DeserializeObject<FCMError>(sresult, new FCMErrorsJsonConverter());
                            fcmError.RawErrorText = sresult;
                            result.Success = false;
                            result.Error = fcmError;
                        }
                        else
                        {
                            result.ProviderResponse = sresult;
                        }
                    }
                    catch (Exception ex)
                    {
                        result.Error = new DeliveryProviderGenericError(ex);
                    }
                }
            }
            catch (Exception ex)
            {
                result.Error = new DeliveryProviderGenericError(ex);
                result.Success = false;
            }

            return result;
        }

        public override void UnsubscribeFromTopic(string topic, string deviceId)
        {
            if (string.IsNullOrEmpty(topic))
                throw new ArgumentNullException(nameof(topic));

            if (string.IsNullOrEmpty(deviceId))
                throw new ArgumentNullException(nameof(deviceId));


            var json = new JObject
            {
                ["to"] = PrefixTopicIfNeeded(topic),
                ["registration_tokens"] = new JArray(deviceId)
            };

            var stringContent = new StringContent(json.ToString(Formatting.None), Encoding.UTF8, "application/json");

            using (var client = new HttpClient())
            {
                //key=<> non rispetta lo standard e quindi solleverebbe un'eccezione.
                client.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", $"key={ServerKey}");

                var postResult = client.PostAsync("https://iid.googleapis.com/iid/v1:batchRemove", stringContent).GetAwaiter().GetResult();
                if (!postResult.IsSuccessStatusCode)
                {
                    var sresult = postResult.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                    throw new Exception(sresult);
                }
            }
        }

        public override void SubscribeToTopic(string topic, string deviceId)
        {
            if (string.IsNullOrEmpty(topic))
                throw new ArgumentNullException(nameof(topic));

            if (string.IsNullOrEmpty(deviceId))
                throw new ArgumentNullException(nameof(deviceId));

            var json = new JObject
            {
                ["to"] = PrefixTopicIfNeeded(topic),
                ["registration_tokens"] = new JArray(deviceId)
            };

            var stringContent = new StringContent(json.ToString(Formatting.None), Encoding.UTF8, "application/json");

            using (var client = new HttpClient())
            {
                //key=<> non rispetta lo standard e quindi solleverebbe un'eccezione.
                client.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", $"key={ServerKey}");

                var postResult = client.PostAsync("https://iid.googleapis.com/iid/v1:batchAdd", stringContent).GetAwaiter().GetResult();
                if (!postResult.IsSuccessStatusCode)
                {
                    var sresult = postResult.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                    throw new Exception(sresult);
                }
            }
        }

        private static string PrefixTopicIfNeeded(string topic)
        {
            if (topic.StartsWith("/topics/", StringComparison.InvariantCultureIgnoreCase))
                return topic;

            return $"/topics/{topic}";
        }

        private static string RemoveTopicPrefixIfNeeded(string topic)
        {
            if (topic.StartsWith("/topics/", StringComparison.InvariantCultureIgnoreCase))
                return topic.Substring(8);

            return topic;
        }
    }
}
