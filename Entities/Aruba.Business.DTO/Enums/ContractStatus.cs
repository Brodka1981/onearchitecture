using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.Enums
{
    public enum ContractStatus
    {
        ToBeActivated = 1,
        Activating = 2,
        Active = 3,
        ToBeExpired = 4,
        Expiring = 5,
        Expired = 6,
        ToBeSuspended = 7,
        Suspending = 8,
        Suspended = 9,
        ToBeCancelled = 10,
        Cancelling = 11,
        Cancelled = 12,
    }
}
