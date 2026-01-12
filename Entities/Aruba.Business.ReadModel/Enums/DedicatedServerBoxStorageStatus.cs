using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.Enums
{
    public enum DedicatedServerBoxStorageStatus
    {
        Creating = 1,
        Active = 2,
        Upgrading = 3,
        Suspend = 4,
        Deleted = 5,
        Maintenance = 6,
        Unavailable = 7,
    }
}
