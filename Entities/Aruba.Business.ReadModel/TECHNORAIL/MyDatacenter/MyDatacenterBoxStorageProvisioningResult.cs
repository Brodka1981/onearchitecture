using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class MyDatacenterBoxStorageProvisioningResult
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

        public List<MyDatacenterBoxStorageProvisioningResultDetail> Details { get; set; }
    }

    public class MyDatacenterBoxStorageProvisioningResultDetail
    {
        public int ServiceId { get; set; }
        public bool Success { get; set; }
        public string ProcessAction { get; set; }
        public string Error { get; set; }
    }
}
