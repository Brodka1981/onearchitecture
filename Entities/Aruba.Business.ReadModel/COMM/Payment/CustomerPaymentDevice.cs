using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CustomerPaymentDevice
    {
        public int ID { get; set; }        
        public string Name { get; set; }        
        public DeviceType DeviceType { get; set; }
        public DateTime? ExpireDate { get; set; }
        public string TokenMasked { get; set; }
        public string ProviderName { get; set; }
        public int ServiceCount { get; set; }
        public string AccountHolder { get; set; }
        public PaymentDeviceStatus Status { get; set; }
        public decimal? AuthenticationAmount { get; set; }
        public string IbanTrusted { get; set; }
        public decimal? WalletAmount { get; set; }
        public decimal? WalletOvedraftLimit { get; set; }
        public bool? IsTrial { get; set; }
    }
}
