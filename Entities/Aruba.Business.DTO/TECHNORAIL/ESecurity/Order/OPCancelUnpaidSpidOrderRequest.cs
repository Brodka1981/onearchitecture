using Aruba.Business.ReadModel;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class OPCancelUnpaidSpidOrderRequest
    {
        public List<OrderToDelete> OrdersToDelete { get; set; }
    }
}
