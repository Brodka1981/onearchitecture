using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class SignalledPayment
    {
        public int SignalledPaymentID { get; set; }
        public int CompanyID { get; set; }
        public int CompanyPaymentTypeID { get; set; }
        public int SignalledPaymentStatusID { get; set; }
        public int OrderID { get; set; }
        public string Description { get; set; }
        public int CurrencyID { get; set; }
        public decimal Amount { get; set; }
        public string ShopCode { get; set; }
        public string AuthorizationCode { get; set; }
        public string PayerName { get; set; }
        public string PayerEmail { get; set; }
        public System.DateTime PaymentDate { get; set; }
        public System.DateTime CreatedOnUtc { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOnUct { get; set; }
        public string ModifiedBy { get; set; }
    }
}
