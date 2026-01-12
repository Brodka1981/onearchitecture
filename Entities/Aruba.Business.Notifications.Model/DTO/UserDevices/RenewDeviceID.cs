using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.Notifications.Model.DTO
{
    public sealed class RenewDeviceID
    {
        public string ServiceTypeCode { get; set; }
        public string OldDeviceID { get; set; }
        public string NewDeviceID { get; set; }
        public string Provider { get; set; }
    }
}
