using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class GetOffice365UnprocessedOrdersResult
    {
        public List<OrderToProcess> Orders { get; set; }
    }

    public class OrderToProcess 
    {
        public int IdItems { get; set; }
    }

    public class Office365UnprocessedOrder
    {
        //public int IdItems { get; set; }
        public Nullable<int> OrderID { get; set; }
        public Nullable<int> ServiceID { get; set; }
        public int Quantity { get; set; }
        public int Duration { get; set; }
        public int IsRenew { get; set; }
        public bool IsCancelled { get; set; }
        public int RenewDurationInThisOrder { get; set; }
    }

    public class Office365OrderStatus
    {
        public int Office365ID { get; set; }
        public int IdStatus { get; set; }

    }


}
