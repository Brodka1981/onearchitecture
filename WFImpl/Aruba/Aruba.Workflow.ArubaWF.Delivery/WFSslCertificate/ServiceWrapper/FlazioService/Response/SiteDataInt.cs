using Newtonsoft.Json;
using System;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper
{
    public class SiteDataInt
    {
        [JsonProperty("ref")]
        public int Ref { get; set; }

        [JsonProperty("accountHolder")]
        public string AccountHolder { get; set; } = string.Empty;

        [JsonProperty("domainName")]
        public string DomainName { get; set; } = string.Empty;

        [JsonProperty("activation_date")]
        public DateTime ActivationDate { get; set; }

        [JsonProperty("active")]
        public string Active { get; set; }
    }
}
