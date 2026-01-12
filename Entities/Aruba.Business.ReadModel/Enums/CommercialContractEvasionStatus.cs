using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.Enums
{
    public enum CommercialContractEvasionStatus
    {
        ToBePaidFirstOrder = 1,
        ToBePaidUpgrade = 2,
        ToBePaidRenew = 3,
        ToDispatchFirstOrder = 11,
        ToDispatchUpgrade = 12,
        ToDispatchRenew = 13,
        DispatchedFirstOrder = 101,
        DispatchedUpgrade = 102,
        DispatchedRenew = 103
    }
}
