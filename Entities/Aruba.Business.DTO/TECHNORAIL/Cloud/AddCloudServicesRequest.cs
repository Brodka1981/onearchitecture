using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class AddCloudServicesRequest
    {
        public string UserName { get; set; }
        public List<CloudService> CloudServices { get; set; }
    }
}
