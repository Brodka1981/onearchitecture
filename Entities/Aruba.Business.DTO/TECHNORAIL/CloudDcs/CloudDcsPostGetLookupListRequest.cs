using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CloudDcsPostGetLookupListRequest
    {

        public bool GetPrices { get; set; }
        public List<CloudDcsServiceIdentifier> Services { get; set; }

        public CloudDcsPostGetLookupListRequest()
        {
            GetPrices = false;
            Services = new List<CloudDcsServiceIdentifier>();
        }
    }
}
