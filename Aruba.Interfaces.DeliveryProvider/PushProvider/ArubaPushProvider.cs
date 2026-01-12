using Aruba.Business.Notifications.Model.DeliveryProvider;
using Aruba.Interfaces.DeliveryProvider.Entities;
using Aruba.Interfaces.DeliveryProvider.Interfaces;
using Aruba.Interfaces.Notifications.Model.Extensions;
using Aruba.Interfaces.Notifications.Model.XMLParameters;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net.Http;
using System.Text;

namespace Aruba.Interfaces.DeliveryProvider.PushProvider
{
    public class ArubaPushProvider : IDeliveryProvider
    {
        public ArubaPushProvider(string config)
        {
            var pushConfig = PushProviderConfig.ParseConfig(config);
            if (pushConfig.FCM != null)
                FCM = new FCMProvider(pushConfig.FCM);
            if (pushConfig.HMS != null)
                HMS = new HMSProvider(pushConfig.HMS);
        }

        public FCMProvider FCM { get; set; }
        public HMSProvider HMS { get; set; }

        public SendResult Send(IMessage message)
        {
            PushRecipient recipient = XMLHelper.ParseXml<PushRecipient>(message.Recipient);
            var provider = GetProviderByProviderName(recipient.Provider);
            return provider.Send(message.Content, recipient);
        }

        public void SubscribeToTopic(string topicName, string deviceId, string providerName)
        {
            PushProviderBase provider = GetProviderByProviderName(providerName);
            provider.SubscribeToTopic(topicName, deviceId);
        }

        public void UnsubscribeFromTopic(string topicName, string deviceId, string providerName)
        {
            PushProviderBase provider = GetProviderByProviderName(providerName);
            provider.UnsubscribeFromTopic(topicName, deviceId);
        }

        private PushProviderBase GetProviderByProviderName(string providerName)
        {
            //When is null or empty we assume is called by an old procedure which is not
            //already updated to handle not-FCM providers 
            if (string.IsNullOrWhiteSpace(providerName))
                return FCM;

            string providerNameCleaned = providerName.Trim().ToUpper();
            if (string.Equals(providerNameCleaned, "FCM"))
                return FCM;

            if (string.Equals(providerNameCleaned, "HMS"))
                return HMS;

            throw new ArgumentException($"ProviderName '{providerName}' is unknown");
        }


    }
}
