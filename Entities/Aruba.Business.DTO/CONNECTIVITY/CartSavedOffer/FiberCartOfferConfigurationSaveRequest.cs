using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class FiberCartOfferConfigurationSaveRequest
    {
        public List<ConfigurationEntry> ConfigurationEntries { get; set; }

        public string NotificationPhoneNumber { get; set; }
        public string NotificationEmailAddress { get; set; }

        public class ConfigurationEntry
        {
            public string Key { get; set; }
            public string Value { get; set; }
        }
    }
}
