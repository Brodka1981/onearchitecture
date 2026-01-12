using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CloudDcsSWAASRegion
    {
        public string RegionId { get; set; }
        public string RegionName { get; set; }

        public CloudDcsSWAASRegion() { }

        public CloudDcsSWAASRegion(string regionId, string regionName)
        {
            RegionId = regionId;
            RegionName = regionName;
        }
    }
}
