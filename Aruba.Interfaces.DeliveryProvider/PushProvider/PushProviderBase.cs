using Aruba.Interfaces.DeliveryProvider.Entities;
using Aruba.Interfaces.DeliveryProvider.Interfaces;
using Aruba.Interfaces.Notifications.Model.XMLParameters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.DeliveryProvider.PushProvider
{
    public abstract class PushProviderBase
    {
        public abstract SendResult Send(string content, PushRecipient recipient);
        public abstract void UnsubscribeFromTopic(string topic, string deviceId);

        public abstract void SubscribeToTopic(string topic, string deviceId);
    }
}
