using System;
using System.Collections.Generic;

namespace Aruba.Interfaces.ImportPaymentProvider
{
    public class PaymentStatistics
    {
        public string CurrencyCode { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
