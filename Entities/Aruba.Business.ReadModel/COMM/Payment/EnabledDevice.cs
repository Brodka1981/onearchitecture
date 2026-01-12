using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class EnabledDevice
    {
        public int ID { get; set; }
        public int ServiceType { get; set; }
        public string Name { get; set; }
        public int DeviceType { get; set; }
    }
}
