using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class DcServiceAutomaticCharge
    {
        public DcServiceType ServiceType { get; set; }
        public int ServiceID { get; set; }
        public DeviceType DeviceType { get; set; }
        public int DeviceID { get; set; }
        public string Login { get; set; }
        public int LoginID { get; set; }
        public int CustomerID { get; set; }
        public string Email { get; set; }        
    }
}
