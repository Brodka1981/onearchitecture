using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.Billing.Enums
{
    public enum OrderStatus
    {
        Inserted = 1,

        ToBeProcessed = 2,

        Processing = 3,

        Processed = 4,

        Cancelled = 5,
    }
}
