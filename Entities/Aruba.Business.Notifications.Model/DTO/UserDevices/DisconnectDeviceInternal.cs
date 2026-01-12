using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.Notifications.Model.DTO
{
    public sealed class DisconnectDeviceInternal
    {
        public string ServiceTypeCode { get; set; }
        public string User { get; set; }
        public string DeviceID { get; set; }
    }
}
