using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.Enums
{
    public enum CloudServiceState
    {
        WaitingForPayment = 6,
        Cancelled = 12,
        InActivation = 1,
        Active = 2,
        ActivationKO = 7,
        Terminated = 9,
        CreditExpired = 26,
    }
}
