using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.Enums
{
    public enum ConguagliOrdiniCommercialiStatuses
    {
        ToProcess,
        OrderCreated,
        Discounted,
        ToSendAgain,
        Completed,
        Aborted
    }
}
