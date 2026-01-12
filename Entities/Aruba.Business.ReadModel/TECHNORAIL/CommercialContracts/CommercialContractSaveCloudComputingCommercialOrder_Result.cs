using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractSaveCloudComputingCommercialOrder_Result
    {
        public bool Success { get; set; }
        public string ResultMessage { get; set; }
        public int OrderId { get; set; }
        public int CloudServiceId { get; set; }
        public int ResultCode { get; set; }
        public List<CommercialContractOrderItemInfo> OrderItemsInserted { get; set; }
    }
}
