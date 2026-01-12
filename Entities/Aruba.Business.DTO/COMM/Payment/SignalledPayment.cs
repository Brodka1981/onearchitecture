using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class SignalledPayment
    {        
        public int SignalledPaymentID { get; set; }
        public string PaymentTypeCode { get; set; }
        public string PaymentTypeSubCode { get; set; }
        public string CompanyCode { get; set; } 
        public string UserName { get; set; }
        public int SignalledPaymentStatusID { get; set; }
        public string OrderCode { get; set; }
        public string Description { get; set; }
        public string CurrencyCode { get; set; }
        public decimal Amount { get; set; }
        public string ShopCode { get; set; }
        public string AuthorizationCode { get; set; }
        public string PayerName { get; set; }
        public string PayerEmail { get; set; }
        public DateTime PaymentDate { get; set; }
    }
}
