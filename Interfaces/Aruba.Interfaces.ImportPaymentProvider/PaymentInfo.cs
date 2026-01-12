using System;
using System.Collections.Generic;

namespace Aruba.Interfaces.ImportPaymentProvider
{
    public class PaymentInfo
    {
        public string CompanyCode { get; set; }
        public string CustomerCode { get; set; }
        public DateTime PaymentDate { get; set; }
        public DateTime CreditDate { get; set; }

        public string CurrencyCode { get; set; }
        public decimal Amount { get; set; }

        public string PaymentTypeCode { get; set; }
        public string PaymentTypeSubCode { get; set; }
        //public string PaymentStatus { get; set; }
        //public int PaymentStatusID { get; set; }

        public string TransactionID { get; set; }
        public string AuthorizationCode { get; set; }
        public string BankTransactionCode { get; set; }

        public List<PaymentOrder> PaymentOrders { get; set; }



        //public string CustomerCode { get; set; }
        //public int PaymentTypeID { get; set; }
        //public string CompanyCode { get; set; }

        //public int PaymentID { get; set; }
        //public string AuthorizationCode { get; set; }
        //public string BankTransactionCode { get; set; }
        //public string VCC { get; set; }
        //public string PostOffice { get; set; }
        //public string PostalSlipRef { get; set; }
        //public string PostalSlipCheck { get; set; }
        //public string TransactionID { get; set; }

        //public decimal Amount { get; set; }
        //public DateTime CreditDate { get; set; }
        //public DateTime PaymentDate { get; set; }
        //public string CurrencyCode { get; set; }
        //public string PaymentStatus { get; set; }
        //public string PaymentTypeSubCode { get; set; }
        //public int PaymentStatusID { get; set; }
    }
}
