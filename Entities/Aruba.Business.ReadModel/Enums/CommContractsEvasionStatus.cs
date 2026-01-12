using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.Enums
{
    public enum CommContractsEvasionStatus
    {
        WaitingForPaymentFirstPurchase = 1,
        WaitingForPaymentUpgrade = 2,
        WaitingForPaymentRenew = 3,
        ToEvadeFirstPurchase = 11,
        ToEvadeUpgrade = 12,
        ToEvadeRenew = 13,
        ToEvadeFlexible = 21,
        Evaded = 100,
        EvadedFirstPurchase = 101,
        EvadedUpgrade = 102,
        EvadedRenew = 103,
        EvadedFlexible = 201
    }
}
