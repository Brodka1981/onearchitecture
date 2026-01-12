using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.Enums
{
    public enum OrderCacheAction
    {
        None = 0,
        FullRefresh = 1,
        ActiveOrders = 2,
        SingleOrder = 3,
        ServiceOrders = 4
    }
}
