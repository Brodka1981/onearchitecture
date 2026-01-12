using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class PaymentInfo
    {
        public int PaymentID { get; set; }
        public string CustomerCode { get; set; }
        public string PaymentTypeCode { get; set; }
        public string PaymentTypeSubCode { get; set; }
        public string CompanyCode { get; set; }

        public int PaymentStatusID { get; set; }

        //payment data to be filled as per different payment type
        //public string InvoiceReference { get; set; }
        public string AuthorizationCode { get; set; }
        public string BankTransactionCode { get; set; }
        public string VCC { get; set; }
        public string PostOffice { get; set; }
        public string PostalSlipRef { get; set; }
        public string PostalSlipCheck { get; set; }
        public string TransactionID { get; set; }

        public decimal Amount { get; set; }
        public DateTime CreditDate { get; set; }
        public DateTime PaymentDate { get; set; }
        public string CurrencyCode { get; set; }
        public List<PaymentOrderInfo> PaymentOrders { get; set; }
    }
}
