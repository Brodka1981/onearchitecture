using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class AddCloudUserRequest
    {
        public int IDLogin { get; set; }
        public int? CompanyID { get; set; }
        public List<CloudService> CloudServices { get; set; }
    }
}
