using System.Collections.Generic;

namespace Aruba.Business.Notifications.Model.DeliveryProvider
{
    public class PushProviderConfigValidationResult
    {
        public PushProviderConfigValidationResult(string name)
        {
            Name = name;
        }

        public string Name { get; }
        public bool Success { get; set; }
        public List<string> MissingProperties { get; } = new List<string>();
    }
}
