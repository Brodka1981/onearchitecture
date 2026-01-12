using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;



namespace Aruba.Voucher.Domain
{
    public class Order
    {
        public string OrderCode { get; set; }

        public int CompanyID { get; set; }
        public int LoginID { get; set; }
        public string SalesAreaCode { get; set; }

        public OrderItem[] OrderItems { get; set; }
    }

    public class OrderItem
    {
        public string OrderItemID { get; set; }
        public VoucherPurchaseType PurchaseType { get; set; }
        public decimal Amount { get; set; }
        public string ArticleCode { get; set; }
        public int ProductTypeID { get; set; }
    }


}
