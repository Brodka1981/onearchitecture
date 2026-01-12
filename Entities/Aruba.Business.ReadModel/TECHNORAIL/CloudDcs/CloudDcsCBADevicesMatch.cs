using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CloudDcsCBADevicesMatch
    {
        public int OldDeviceId { get; set; }
        public int NewDeviceId { get; set; }
        public Enums.DeviceType DeviceType { get; set; }

    }
}
