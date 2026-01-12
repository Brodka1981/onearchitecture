using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.Enums
{
    public enum StatusTypes
    {
        Waiting = 0,
        Activating = 1,
        Active = 2,
        Modifying = 3,
        Expiring = 9,
        ToBeExpired = 10,
        Suspending = 88,
        Suspended = 89,
        Seizing = 90,
        Seized = 91,
        Deleting = 98,
        Deleted = 99
    }
}