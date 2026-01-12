using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO 
{
    public class MyDatacenterMultiOrder
    {
        public List<ServiceOrderToProcess> ServiceOrdersToProcess { get; set; }
        public List<int> OrdersInserted { get; set; }
        public decimal TotalOrder { get; set; }
        public List<ArubaOrderItem> ArubaOrderItems { get; set; }
        public List<DTO.Voucher.VoucherDiscountUsed> VouchersUsed { get; set; }
        public int MainOrderId { get; set; }
        public int MainServiceId { get; set; }
        public bool IsPaidByThirdParty { get; set; }
        public bool SetOrderProccesed { get; set; }
    }
}
