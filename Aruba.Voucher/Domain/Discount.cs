using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;



namespace Aruba.Voucher.Domain
{
    public class Discount
    {
        //public VoucherDiscountFailedReason? FailedReason { get; set; }
        //public string Message { get; set; }


        public DiscountItem[] DiscountItems { get; set; }
        public FailedDiscountItem[] FailedDiscountItems { get; set; }
    }

    public class DiscountItem
    {
        public decimal DiscountAmount { get; set; }
        public string[] OrderItemIDs { get; set; }
        public string DiscountArticleCode { get; set; }
    }

        
    public class FailedDiscountItem
    {
        public string OrderItemID { get; set; }
        public VoucherDiscountItemFailedReason Reason { get; set; }
        public string Message { get; set; }
    }

}
