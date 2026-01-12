using Aruba.Business.ReadModel.SDN;
using Aruba.Business.ReadModel.TECHNORAIL.CloudDcs.SQLQueryResults;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CloudDcsServicesWithRegion
    {
        public int ServiceId { get; set; }

        public Enums.CloudDcsServiceType ServiceType { get; set; }
        public string ServiceName { get; set; }
        public string CustomServiceName { get; set; }

        public string Region { get; set; }

        public CloudDcsServicesWithRegion(CloudDcsServiceWithRegion_QueryResult dbentity) 
        {
            ServiceId = dbentity.ServiceId;
            ServiceType = (Enums.CloudDcsServiceType)dbentity.ServiceType;
            ServiceName = dbentity.ServiceName;
            CustomServiceName = dbentity.CustomServiceName;
            Region = dbentity.Region;
        }
    }
}
