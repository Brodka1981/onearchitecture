using System;
using System.Collections.Generic;
using Aruba.Business.ReadModel.Enums;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Aruba.Business.ReadModel
{
    public class CloudDcsFirewall
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Model { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public CloudDcsFirewallStatus Status { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public CloudDcsFirewallConfigurationMode? ConfigurationMode { get; set; }
        public string ServerFarmCode { get; set; }
        //public List<string> IncludedInFolders { get; set; } = null;
        public DateTime? ActivationDate { get; set; }
        public DateTime? ExpirationDate { get; set; } = null;

    }
}
