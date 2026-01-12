using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.Notifications.Model.DeliveryProvider
{
    public class PushProviderConfig : IDeliveryProviderConfig
    {

        public FCMProviderConfig FCM { get; set; }
        public HMSProviderConfig HMS { get; set; }

        public string GetJson()
        {
            return JsonSerializer.ObjectToString(this);
        }

        public static PushProviderConfig ParseConfig(string config)
        {
            PushProviderConfig resp;


            //if (config.StartsWith(@"{""ServiceAccountKey"))
            //{
            //    resp = new PushProviderConfig();
            //    resp.FCM = FCMProviderConfig.ParseConfig(config);                 
            //}
            //else
            //{
            resp = JsonSerializer.StringToObject<PushProviderConfig>(config);
            //}

            return resp;
            //return JsonSerializer.StringToObject<PushProviderConfig>(config);
        }

        public bool ValidateConfig(out string missingPropertiesMessage)
        {
            List<PushProviderConfigValidationResult> results = ValidateProviders();

            bool resp = results.All(a => a.Success);
            if (resp)
                missingPropertiesMessage = null;
            else
                missingPropertiesMessage = CreateMissingPropertiesMessage(results);

            return resp;
        }

        private List<PushProviderConfigValidationResult> ValidateProviders()
        {
            List<PushProviderConfigValidationResult> resp = new List<PushProviderConfigValidationResult>();

            resp.Add(Validate("FCM", FCM));
            resp.Add(Validate("HMS", HMS));

            return resp;
        }

        private PushProviderConfigValidationResult Validate(string name, PushProviderConfigBase provider)
        {
            PushProviderConfigValidationResult resp = new PushProviderConfigValidationResult(name);
            provider.Validate(resp);
            return resp;
        }

        private string CreateMissingPropertiesMessage(List<PushProviderConfigValidationResult> results)
        {
            StringBuilder sb = new StringBuilder();

            bool isFirst = true;
            foreach (PushProviderConfigValidationResult result in results)
            {
                foreach (var item in result.MissingProperties)
                {
                    if (isFirst)
                        isFirst = false;
                    else
                        sb.Append(',');

                    sb.Append($"{result.Name}.{item}");
                }
            }

            return sb.ToString();
        }
    }
}
