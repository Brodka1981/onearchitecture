using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CloudService
    {
        public string ServiceType { get; set; }
        public string ServiceID { get; set; }
        public int DataCenterID { get; set; }
        public DateTime NewExpiryDate { get; set; }
    }
}
