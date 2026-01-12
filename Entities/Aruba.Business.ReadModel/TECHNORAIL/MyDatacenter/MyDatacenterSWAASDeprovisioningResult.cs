using System.Collections.Generic;
using System.Linq;

namespace Aruba.Business.ReadModel
{
    public class MyDatacenterSWAASDeprovisioningResult
    {
        public int NumDeprovisioningSuccess
        {
            get
            {
                return Details.Count(d => d.Success == true);
            }
        }

        public int NumDeprovisioningError
        {
            get
            {
                return Details.Count(d => d.Success == false);
            }
        }

        public List<MyDatacenterSWAASDeprovisioningResultDetail> Details { get; set; }
    }

    public class MyDatacenterSWAASDeprovisioningResultDetail
    {
        public int ServiceId { get; set; }
        public bool Success { get; set; }
        public string ProcessAction { get; set; }
        public string Error { get; set; }
    }
}
