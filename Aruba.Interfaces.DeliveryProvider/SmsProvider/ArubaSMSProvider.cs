using Aruba.Business.Notifications.Model.DeliveryProvider;
using Aruba.Interfaces.DeliveryProvider.Entities;
using Aruba.Interfaces.DeliveryProvider.Interfaces;
using Aruba.ServiceReferences;
using System;

namespace Aruba.Interfaces.DeliveryProvider.SmsProvider
{
    public class ArubaSMSProvider : IDeliveryProvider
    {
        public ArubaSMSProviderConfig Config { get; set; }


        public ArubaSMSProvider(string config)
        {
            Config = ArubaSMSProviderConfig.ParseConfig(config);
        }

        public SendResult Send(IMessage message)
        {
            var result = new SendResult();
            result.Success = true;

            try
            {
                ServiceManager serviceManager = new ServiceManager();
                using (var smsService = serviceManager.GetSmsService())
                {
                    smsService.Endpoint.Address = new System.ServiceModel.EndpointAddress(Config.ServiceURL);

                    var auth = new ServiceReferences.SmsService.AuthenticationHeader();
                    auth.Username = Config.Username;
                    auth.Password = Config.Password.GetClearTextValue();

                    var smsResponse = smsService.SendSms(auth, message.Recipient, message.Content, message.Sender);
                    if (!smsResponse.Success)
                    {
                        
                        result.Success = false;                        
                        result.Error = new SMSError(smsResponse);
                    }
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Error = new DeliveryProviderGenericError(ex);
            }

            return result;
        }
    }
}
