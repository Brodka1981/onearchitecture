using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CustomerDeviceService
    {
        public int ServiceId { get; set; }
        public ServiceType ServiceType { get; set; }
        public string ServiceName { get; set; }
        public bool IsEnabled { get; set; }
        public DateTime? ExpireDate { get; set; }
    }
}
