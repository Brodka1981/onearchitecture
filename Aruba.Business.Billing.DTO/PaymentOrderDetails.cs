using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.Billing.DTO
{
    public class PaymentOrderDetails
    {
        //public int OrderID { get; set; }
        public string OrderCode { get; set; }
        public string OrderPaymentStatus { get; set; }
        public string ServiceType { get; set; }
        public string ServiceDetail { get; set; }
        public decimal? Amount { get; set; }
        public DateTime? OrderDate { get; set; }
        public string Username { get; set; }
        public decimal? PaymentAmount { get; set; }
        public decimal? ActiveRebate { get; set; }
        public decimal? PassiveRebate { get; set; }
        public int? OrderPaymentStatusID { get; set; }


    }
}
