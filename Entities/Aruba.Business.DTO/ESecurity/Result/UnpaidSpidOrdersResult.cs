using Aruba.Business.ReadModel;
using System.Collections.Generic;

namespace Aruba.Business.DTO.ESecurity.Result
{
    public class UnpaidSpidOrdersResult : BaseResult
    {
        public List<OrderToDelete> OrdersToDelete { get; set; }
    }
}
