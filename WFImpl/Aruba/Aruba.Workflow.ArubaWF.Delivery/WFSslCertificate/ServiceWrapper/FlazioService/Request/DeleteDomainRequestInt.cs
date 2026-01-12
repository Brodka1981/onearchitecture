

using Newtonsoft.Json;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper
{
    public class DeleteDomainRequestInt
    {
        [JsonProperty("domain")] 
        public string Domain { get; set; } = string.Empty;
    }
}