using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Business.DTO
{
    public class CreditCardPaymentInternal: CreditCardPayment
    {
        public string CerberoToken { get; set; }
    }
}
