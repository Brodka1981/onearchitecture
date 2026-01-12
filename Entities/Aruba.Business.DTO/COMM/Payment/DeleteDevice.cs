using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Business.DTO
{
    public class DeleteDevice
    {
        public int DeviceId { get; set; }
        public DeviceType DeviceType { get; set; }
        

    }
}
