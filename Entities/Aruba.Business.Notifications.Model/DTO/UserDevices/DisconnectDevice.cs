using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.Notifications.Model.DTO
{
    public class DisconnectDevice
    {
        public string ServiceTypeCode { get; set; }
        public string DeviceID { get; set; }
        public string Provider { get; set; }
    }
}
