using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CloudServiceToMigrate
    {
        public string ServiceType { get; set; }
        public int ServiceID { get; set; }
        public int CloudID { get; set; }
        public int ArticleID { get; set; }
        public int DataCenterID { get; set; }
        public DateTime NewExpiryDate { get; set; }
    }
}
