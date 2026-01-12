using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public enum CloudRechargeStatus
    {
        WaitingForPayment = 6,
        Cancelled = 12,
        Processing = 20,
        Processed = 21,
        ProcessingFailed = 27,
        ToValidate = 62,
        Validated = 63,
        Saving = 64,
        Suspended = 4
    }
}
