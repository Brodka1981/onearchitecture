using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class SpidServiceDetails
    {
        public int ServiceID { get; set; }
        public Nullable<int> ParentServiceID { get; set; }
        public Nullable<System.DateTime> ActivatedOnUtc { get; set; }
        public Nullable<System.DateTime> ExpiresOnUtc { get; set; }
        public int ServiceStatusID { get; set; }
        public string ProductCode { get; set; }
    }
}
