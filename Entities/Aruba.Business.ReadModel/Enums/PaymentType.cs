using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.Enums
{
    //remarks: name of elements equal to code  value on db
    public enum PaymentType
    {
        CreditCard = 1,
        PayPal = 3,
        WireTransfer = 4,
    }
}