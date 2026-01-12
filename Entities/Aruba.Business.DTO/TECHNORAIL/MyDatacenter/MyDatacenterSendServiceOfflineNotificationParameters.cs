using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{    
    public class MyDatacenterSendServiceOfflineNotificationParameters
    {
        public int ServiceID { get; set; }
        public DTO.Enums.MyDatacenterModuleType ServiceType { get; set; }
    }
}
