using Newtonsoft.Json;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper
{
    public class EditMappedCertificateRequestInt
    {
        [JsonProperty("domain")]
        public string Domain { get; set; } = string.Empty;

        [JsonProperty("certificate")]
        public string Certificate { get; set; } = string.Empty;

    }

}