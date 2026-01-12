using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.Enums
{
    public enum CloudRechargeState
    {        
        WaitForPayment = 6,
        Cancelled = 12,
        InEvasion = 20,
        Evaded = 21,
        EvasionFailed = 27,
        ToValidate = 62,
        Validated = 63,
        SaveInProgress = 64
    
    }
}
