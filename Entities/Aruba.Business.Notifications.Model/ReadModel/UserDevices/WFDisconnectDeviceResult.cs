using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public sealed class WFDisconnectDeviceResult
    {
        public bool Success { get; set; }
        public int ConnectedUserDevices { get; set; }
    }
}
