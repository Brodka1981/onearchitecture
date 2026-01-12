using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CustomerDeviceInfo
    {
        public int DeviceID { get; set; }
        public Enums.DeviceType DeviceType { get; set; }
        public string TokenMasked { get; set; }
        public PaymentDeviceStatus Status { get; set; }
        public DateTime? ExpireDate { get; set; }
    }
}
