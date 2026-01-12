using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class InsertPaymentResult
    {
        public PaymentInfo PaymentInfo { get; set; }
        public SignalledPayment SignalledPayment  { get; set; } 

        public OrderInfo[] OrdersInfos { get; set; }
        public string[] OrderCodes_ToBeProcessed { get; set; }
    }
}

