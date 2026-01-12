using Aruba.Business.Notifications.Model.DeliveryProvider;
using Aruba.Interfaces.DeliveryProvider.Entities;
using Aruba.Interfaces.DeliveryProvider.PushProvider.HMS;
using Aruba.Interfaces.Notifications.Model.XMLParameters;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;

namespace Aruba.Interfaces.DeliveryProvider.PushProvider
{
    public class HMSProvider : PushProviderBase
    {

        public HMSProviderConfig HMSConfig { get; set; }
        public AGConnectApp AGConnectApp { get; set; }
        public AGConnectMessaging Messaging => AGConnectApp.Messaging;

        //public string SendUrl => @"https://push-api.cloud.huawei.com/v1";
        //public string LoginUrl => @"https://oauth-login.cloud.huawei.com/oauth2/v3/token";
        //public string ServiceAccountKey { get; private set; }
        //public string ProjectID { get; private set; }
        //public string ServerKey { get; private set; }

        public HMSProvider(HMSProviderConfig hmsConfig)
        {
            HMSConfig = hmsConfig;
            Init();
            //ServiceAccountKey = hmsConfig.ServiceAccountKey.GetClearTextValue();
            //ServerKey = hmsConfig.ServerKey?.GetClearTextValue();

            //var obj = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(ServiceAccountKey);
            //ProjectID = obj.project_id;
        }

        private void Init()
        {
            if (!HMSConfig.Enabled)
                return;

            HMSServiceAccountKeyDetails appOptions = HMSConfig.GetCustomDetails();
            AGConnectApp = new AGConnectApp(appOptions);
        }

        public override SendResult Send(string content, PushRecipient recipient)
        {
            var result = new SendResult();
            result.Success = true;

            try
            {
                string payload = CreatePayload(content, recipient);
                SingleMessageResponse response = Messaging.SendAsync(payload).GetAwaiter().GetResult();
                result.Success = response.SendMessageSucceed();

                if (result.Success)
                    result.ProviderResponse = response.RawResponse;
                else
                    result.Error = new HMSError()
                    {
                        RawErrorText = response.RawResponse
                    };

            }
            catch (Exception ex)
            {
                result.Error = new DeliveryProviderGenericError(ex);
                result.Success = false;
            }

            return result;
        }

        public static string CreatePayload(string content, PushRecipient recipient)
        {
            var payload = JsonConvert.DeserializeObject<JObject>(content);
            if (payload["message"] == null)
            {
                var newPayload = new JObject();
                newPayload["message"] = payload;
                payload = newPayload;
            }

            if (recipient.IsTopic())
            {
                payload["message"]["topic"] = RemoveTopicPrefixIfNeeded(recipient.Value);
            }
            else
            {
                payload["message"]["token"] = new JArray(recipient.Value);
            }
            var apnsEscaped = EscapeSingleQuotes(payload["message"]["apns"]);
            if (apnsEscaped != null)
            {
                payload["message"]["apns"] = apnsEscaped;
            }


            //var apns_hms_option = new JObject();
            //apns_hms_option["hms_options"] = hms_options;
            InsertHmsOptions(payload);

            string messageData = GetMessageData(payload["message"]["data"]);
            JToken androidData = GetAndroidData(payload["message"]);

            payload["message"]["data"] = messageData;
            payload["message"]["android"] = androidData;
            //data of both message and message.android must be a string instead of object



            return payload.ToString(Formatting.None);
        }

        private static void InsertHmsOptions(JObject payload)
        {
            //HMS requires the "hms_options": {"target_user_type": <target_user_type_value>} in message.apns
            //where target_user_type_value can be:
            // 1 : Test user
            // 2 : Formal user
            // 3 : VoIP user
            int targetUserType = 1; //Formal user
#if DEBUG
            targetUserType = 1; //Test user
#endif
            var hms_options = new JObject();
            hms_options["target_user_type"] = targetUserType;
            if (payload["message"]["apns"] == null)
            {
                return;
            }
            payload["message"]["apns"]["hms_options"] = hms_options;
        }

        public static JObject EscapeSingleQuotes(JToken message)
        {
            if (message == null)
                return null;
            //JObject parsedMessage = new JObject();
            // parsedMessage["message"] = message.ToString(Formatting.None).Replace("'", "\\\\'");
            //return parsedMessage;
            return JObject.Parse(message.ToString(Formatting.None).Replace("'", "\\\\'"));
        }


        public static JToken GetAndroidData(JToken message)
        {
            var androidData = new JObject();
            if (message == null)
                return null;

            if (message["android"] == null)
                return null;

            if (message["android"]["data"] == null)
                return null;

            if (message["data"] == null)
            {
                androidData["data"] = message["android"]["data"].ToString(Formatting.None).Replace("'", "\\'").Replace("\"", "'");
                return androidData;
            }
            else
            {
                JObject androiDataMerged = (JObject)message["android"]["data"];
                androiDataMerged.Merge(message["data"]);
                JObject android = new JObject();
                var res = androiDataMerged.ToString(Formatting.None).Replace("'", "\\'");
                android["data"] = res.Replace("\"", "'");
                return android;
            }
        }

        public static string GetMessageData(JToken messageData)
        {
            if (messageData == null)
                return null;
            else
                return messageData.ToString(Formatting.None).Replace("'", "\\'").Replace("\"", "'");
        }

        public override void UnsubscribeFromTopic(string topic, string deviceId)
        {
            if (string.IsNullOrEmpty(topic))
                throw new ArgumentNullException(nameof(topic));

            if (string.IsNullOrEmpty(deviceId))
                throw new ArgumentNullException(nameof(deviceId));


            var tokens = new List<string> { deviceId };
            TopicManagementResponse response = Messaging.UnsubscribeFromTopicAsync(tokens, topic).GetAwaiter().GetResult();

        }

        public override void SubscribeToTopic(string topic, string deviceId)
        {
            if (string.IsNullOrEmpty(topic))
                throw new ArgumentNullException(nameof(topic));

            if (string.IsNullOrEmpty(deviceId))
                throw new ArgumentNullException(nameof(deviceId));

            var tokens = new List<string> { deviceId };
            TopicManagementResponse response = Messaging.SubscribeToTopicAsync(tokens, topic).GetAwaiter().GetResult();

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