using System.Collections.Generic;

namespace Aruba.ImportTool.Models
{
    public class ImportBundleMapping
    {
        public string ServerCode { get; set; }
        public string BandwidthCode { get; set; }
        public Dictionary<string, int> Products { get; set; }
    }
}