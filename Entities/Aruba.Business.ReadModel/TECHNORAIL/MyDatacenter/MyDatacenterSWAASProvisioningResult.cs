using System.Collections.Generic;
using System.Linq;

namespace Aruba.Business.ReadModel
{
    public class MyDatacenterSWAASProvisioningResult
    {
        public int NumProvisioningSuccess
        {
            get
            {
                return Details.Count(d => d.Success == true);
            }
        }

        public int NumProvisioningError
        {
            get
            {
                return Details.Count(d => d.Success == false);
            }
        }

        public List<MyDatacenterSWAASProvisioningResultDetail> Details { get; set; }
    }

    public class MyDatacenterSWAASProvisioningResultDetail
    {
        public int ServiceId { get; set; }
        public bool Success { get; set; }
        public string ProcessAction { get; set; }
        public string Error { get; set; }
    }
}
