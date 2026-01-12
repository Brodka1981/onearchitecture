using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.DELIVERY.ESecurity
{
    public class ServiceStatusResult
    {
       public int ServiceID { get; set; }
        public int? ParentServiceID { get; set; }
        public int OrderID { get; set; }
        public int ServiceStatusID { get; set; }
        public string EncryptedIdentityId { get; set; }
        public int NotProvisionedCount { get; set; }
    }
}
