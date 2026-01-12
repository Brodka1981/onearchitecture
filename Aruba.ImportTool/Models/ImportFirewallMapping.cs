using System.Collections.Generic;

namespace Aruba.ImportTool.Models
{
    public class ImportFirewallMapping
    {
        public string ServerCategoryCode { get; set; }
        public string FirewallProductCode { get; set; }
        public Dictionary<string, int> Products { get; set; }
    }
}