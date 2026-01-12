
using System.Collections.Generic;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper
{
    public class SitesResponseInt
    {
        public bool Result { get; set; }
        public string Message { get; set; }

        public List<SiteDataInt> Data { get; set; } = new List<SiteDataInt>();   
        public ErrorResp Error { get; set; }
    }
}