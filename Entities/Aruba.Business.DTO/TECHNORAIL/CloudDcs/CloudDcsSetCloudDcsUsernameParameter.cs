using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CloudDcsSetCloudDcsUsernameParameter
    {
        public List<string> Multiorders { get; set; }
        public List<int> Orders { get; set; }

        public CloudDcsSetCloudDcsUsernameParameter() { }

        public CloudDcsSetCloudDcsUsernameParameter(CloudDcsSetCloudDcsUsernameParameter p) {
            Multiorders = p.Multiorders;
            Orders = p.Orders;

        }
    }
}
