using System;

namespace Aruba.Business.Notifications.Model.DeliveryProvider
{
    public static class DeliveryProviderConfig
    {
        public sealed class DeliveryProviderConfigResult
        {
            public string MissingPropertiesMessage { get; }
            public bool IsSuccess { get; }
            public IDeliveryProviderConfig Config { get; }

            public static DeliveryProviderConfigResult Ok(IDeliveryProviderConfig config)
            {
                return new DeliveryProviderConfigResult(true, null, config);
            }

            public static DeliveryProviderConfigResult Fail(string missingPropertiesMessage = null)
            {
                return new DeliveryProviderConfigResult(false, missingPropertiesMessage, null);
            }

            private DeliveryProviderConfigResult(bool isSuccess, string missingPropertiesMessage, IDeliveryProviderConfig config)
            {
                IsSuccess = isSuccess;
                MissingPropertiesMessage = missingPropertiesMessage;
                Config = config;
            }
        }

        public static DeliveryProviderConfigResult GetDeliveryProviderConfig(int providerTypeID, string config)
        {
            switch ((DeliveryProviderTypes)providerTypeID)
            {
                case DeliveryProviderTypes.SMTP:
                    {
                        var instance = SmtpProviderConfig.ParseConfig(config);
                        if (instance != null)
                            return DeliveryProviderConfigResult.Ok(instance);
                        else
                            return DeliveryProviderConfigResult.Fail();
                    }
                case DeliveryProviderTypes.ArubaSMS:
                    {
                        var instance = ArubaSMSProviderConfig.ParseConfig(config);
                        if (instance != null)
                            return DeliveryProviderConfigResult.Ok(instance);
                        else
                            return DeliveryProviderConfigResult.Fail();
                    }
                case DeliveryProviderTypes.Push:
                    {
                        var instance = PushProviderConfig.ParseConfig(config);
                        if (instance != null)
                        {
                            string missingPropertiesMessage;
                            if (!instance.ValidateConfig(out missingPropertiesMessage))
                                return DeliveryProviderConfigResult.Fail(missingPropertiesMessage);

                            return DeliveryProviderConfigResult.Ok(instance);
                        }
                        return DeliveryProviderConfigResult.Fail();
                    }
                default:
                    {
                        throw new NotImplementedException("Unknown delivery provider");
                    }
            }
        }
    }
}
