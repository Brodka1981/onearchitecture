using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CloudComputingOrderDetail
    {
        public int OrderId { get; set; }
        public bool IsFirstOrder { get; set; }
        public int? VoucherId { get; set; }
        public string VoucherCode { get; set; }
        public decimal RechargePrice { get; set; }
        public DateTime OrderDate { get; set; }        
    }
}
