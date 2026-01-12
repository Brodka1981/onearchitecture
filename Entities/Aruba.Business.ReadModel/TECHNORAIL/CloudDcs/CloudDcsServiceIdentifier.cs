using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CloudDcsServiceIdentifier
    {
        public int Id { get; set; }
        public CloudDcsServiceType ServiceType { get; set; }

        public CloudDcsServiceIdentifier(int id, MyDatacenterModuleType serviceType)
        {
            Id = id;
            ServiceType = (CloudDcsServiceType)serviceType;
        }
    }
}
