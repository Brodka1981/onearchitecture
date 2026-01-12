using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Business.ReadModel
{
    public class CreditCardPaymentResult
    {
        public string PaymentTransactionID { get; set; }

        public CreditCardPaymentState PaymentState { get; set; }

        public enum CreditCardPaymentState
        {
            Paid,
            //JustPaid, FEATURE
            NotPaid
        }
    }
}
