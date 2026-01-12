using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class GenericServerInfo: ServerBaseInfo
    {
        public string ProductCode { get; set; }
        public string ProductDescription { get; set; }
        public string BandwidthCode { get; set; }
        public string BandwidthDescription { get; set; }
        public string PowerCode { get; set; }
        public string PowerDescription { get; set; }
        public bool IsManaged { get; set; }
        public bool Renewable { get; set; }        
        public Dictionary<string, string> OfferDetails { get; set; }
        public Dictionary<string, string> UpgradeDetails { get; set; }
    }
}