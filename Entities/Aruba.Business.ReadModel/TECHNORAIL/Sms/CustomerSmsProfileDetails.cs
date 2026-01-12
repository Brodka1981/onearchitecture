using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CustomerSmsProfileDetails : CustomerSmsProfile
    {
        public string DomainName { get; set; }
        public CustomerPaymentDevice PaymentDevice { get; set; }
        public SmsAutoRenewPackage AutoRenewPackage { get; set; }
        public bool AutoRenewEnabled { get; set; }
        public int? AutoRenewLimit { get; set; }
        public bool? IsActivationCodeAllowed { get; set; }
        public bool? IsResendActivationCodeAllowed { get; set; }
    }
}
