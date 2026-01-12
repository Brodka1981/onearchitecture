using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class FiberCartSavedOfferConfiguration
    {
        public string ConfigurationCode { get; set; }
        public DateTime SavedOnUtc { get; set; }

        public List<ConfigurationEntry> ConfigurationEntries { get; set; }

        public class ConfigurationEntry
        {
            public string Key { get; set; }
            public string Value { get; set; }
        }
    }
}
