using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CloudDcsHybridUserT0
    {
        public string Login { get; set; }
        public string UserName { get; set; }
        public string ResellerTag { get; set; }
        public int CompanyId { get; set; }
        public Enums.CloudDcsMigrationUserType UserType { get; set; }
        public int ServiceCount { get; set; }
        public bool ArubaBusiness { get; set; }
    }



}
