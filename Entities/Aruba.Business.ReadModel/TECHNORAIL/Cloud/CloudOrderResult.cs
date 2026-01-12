using System;

namespace Aruba.Business.ReadModel
{
    public class CloudOrderResult
    {
        public int OrderID { get; set; }        
        public bool SendMail { get; set; }
        public int? ServiceID { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalRecharge { get; set; }
        public decimal TotalDiscount { get; set; }
        public bool IsFirstOrder { get; set; }
        public string CouponUsed { get; set; }
        public decimal VatRate { get; set; }        
    }
}
