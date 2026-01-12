using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Business.ReadModel
{
    public class DevicePaymentResult
    {
        public string PaymentTransactionID { get; set; }

        public DevicePaymentState PaymentState { get; set; }
        public string RedirectURL { get; set; }

        public enum DevicePaymentState
        {
            Paid,
            //JustPaid, FEATURE
            NotPaid
        }
    }
}
