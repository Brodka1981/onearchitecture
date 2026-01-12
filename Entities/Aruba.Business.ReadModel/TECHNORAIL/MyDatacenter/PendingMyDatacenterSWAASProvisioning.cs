using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class PendingMyDatacenterSWAASProvisioning
    {
        public int PendingMyDatacenterSWAASProvisioningId { get; set; }
        public int ServiceId { get; set; }
        public Enums.PendingMyDatacenterSWAASProvisioningType ProvisioningType { get; set; }
        public int? IDItems { get; set; }
        public int? OrderId { get; set; }
    }
}
