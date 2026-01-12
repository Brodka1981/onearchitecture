using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class MyDatacenterBoxStorageProvisioningRequest
    {
        public int RequestId { get; set; }
        public int ServiceId { get; set; }
        public Enums.DedicatedServerBoxStorageProvisioningType ProvisioningType { get; set; }
        public int? ItemId { get; set; }
        public DateTime RequestDate { get; set; }
        public DateTime? ExecutionDate { get; set; }
        public DateTime? BoxStorageCurrentExpiryDate { get; set; }
        public bool Processed { get; set; }
        public int Retries { get; set; }
    }
}
