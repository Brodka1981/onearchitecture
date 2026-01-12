using Aruba.Business.Notifications.Model.DeliveryProvider;
using Aruba.Interfaces.DeliveryProvider.Interfaces;
using Aruba.Interfaces.DeliveryProvider.PushProvider;
using System;

namespace Aruba.Interfaces.DeliveryProvider
{
    public static class DeliveryProviderFactory
    {
        public static IDeliveryProvider CreateDeliveryProvider(DeliveryProviderTypes providerType, string config)
        {
            switch (providerType)
            {
                case DeliveryProviderTypes.SMTP: return new SmtpProvider.SmtpProvider(config);
                case DeliveryProviderTypes.ArubaSMS: return new SmsProvider.ArubaSMSProvider(config);
                case DeliveryProviderTypes.Push: return new ArubaPushProvider(config);
                default: throw new NotImplementedException("Unknown delivery provider");
            }
        }
    }
}
