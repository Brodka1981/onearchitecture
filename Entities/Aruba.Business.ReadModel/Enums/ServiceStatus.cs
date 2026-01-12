using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Business.ReadModel.Enums
{
    public enum ServiceStatus
    {
        Activating = 1,
        Active = 2,
        Suspending = 3,
        Suspended = 4,
        Deactivating = 5,
        Deactivated = 6,
        Created = 7,
        ToBeActivated = 8,
        ToBeUpgraded = 9,
        Deleted = 10,
        ActivatingError = 11,
        DeactivatingError = 12,
        Renewed = 15
    }
}
