using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.Enums
{
    public enum PendingMyDatacenterSWAASProvisioningType
    {
        Activation = 1,
        Upgrade = 2,
        Downgrade = 3,
        Delete = 4,
        ReactivationOnSDN = 5
    }
}
