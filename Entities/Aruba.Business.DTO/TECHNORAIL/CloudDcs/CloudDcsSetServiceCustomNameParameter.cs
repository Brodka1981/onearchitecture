using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CloudDcsSetServiceCustomNameParameter
    {
        public int ServiceId { get; set; }

        public string CustomName { get; set; }

        public DTO.Enums.MyDatacenterModuleType ServiceType { get; set; }

        public CloudDcsSetServiceCustomNameParameter() { }

        public CloudDcsSetServiceCustomNameParameter(DTO.CloudDcsSetCustomName serviceData, Enums.MyDatacenterModuleType serviceType)
        {
            ServiceId = serviceData.Id;
            CustomName = serviceData.CustomName;
            ServiceType = serviceType;
        }
    }
}
