using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Business.DTO
{
    public class DeleteDeviceInternal : DeleteDevice
    {
        public string CerberoToken { get; set; }
        public string AddressIp { get; set; }

        public DeleteDeviceInternal()
        {

        }
        public DeleteDeviceInternal(DeleteDevice deleteDevice)
        {
            this.DeviceId = deleteDevice.DeviceId;
            this.DeviceType = deleteDevice.DeviceType;
        }
    }
}
