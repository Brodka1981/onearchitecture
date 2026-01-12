using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class ActivateCloudOrders
    {
        public int NumberOfOrders { get; set; }
        public List<string> ProcessOnlyLogins { get; set; }
        public string ViesDelays { get; set; }
    }
}
