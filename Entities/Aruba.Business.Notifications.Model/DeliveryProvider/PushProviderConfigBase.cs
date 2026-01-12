using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.Notifications.Model.DeliveryProvider
{
    public abstract class PushProviderConfigBase
    {
        protected abstract string[] RequiredFields { get; }
        protected abstract bool ValidateCustomFields();

        public bool Enabled { get; set; }
        public SecureString ServiceAccountKey { get; set; }

        public string GetJson()
        {
            return JsonSerializer.ObjectToString(this);
        }

        public Dictionary <string, string> GetServiceAccountKeyAsDictionary()
        {
            Dictionary<string, string> resp = new Dictionary<string, string>();

            var config = ServiceAccountKey?.GetClearTextValue();
            var obj = JsonSerializer.StringToObject<JObject>(config);
            foreach (var item in obj)
            {
                resp.Add(item.Key, item.Value?.ToString());
            }         

            return resp;
        }

        public virtual void Validate(PushProviderConfigValidationResult result)
        {
            if (!Enabled)
            {
                result.Success = true;
                return;
            }

            if (!ValidateCustomFields())
            {
                result.Success = false;
                return;
            }

            var config = ServiceAccountKey?.GetClearTextValue();
            if (string.IsNullOrWhiteSpace(config))
            {
                result.Success = false;
                return;
            }

            ValidateServiceAccountKeyFields(result, config);

        }

        protected virtual void ValidateServiceAccountKeyFields(PushProviderConfigValidationResult result, string config)
        {
            result.Success = true;

            try
            {
                var obj = JsonSerializer.StringToObject<JObject>(config);
                foreach (var requiredField in RequiredFields)
                {
                    var field = obj[requiredField] as JValue;
                    if (string.IsNullOrWhiteSpace(field?.Value?.ToString()))
                    {
                        result.MissingProperties.Add(requiredField);
                        result.Success = false;
                    }
                }
            }
            catch (Exception)
            {
                result.Success = false;
            }

        }
    }
}
