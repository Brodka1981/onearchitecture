using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class SendMailForCloudOrderInfo
    {
        public bool IsFirstOrder { get; set; }
        public int OrderID { get; set; }
        public int CloudComputingID { get; set; }
        public int CustomerID { get; set; }
        public decimal TotalRecharge { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal VatRate { get; set; }
        public DateTime OrderDate { get; set; }
        public string CouponUsed { get; set; }

    }
}
