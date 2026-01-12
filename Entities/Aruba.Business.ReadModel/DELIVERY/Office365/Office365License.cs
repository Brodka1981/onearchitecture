using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class Office365License
    {
        public string PrimaryDomainName { get; set; }
	    public int ServiceID { get; set; }
        public ServiceStatuses ServiceStatusID { get; set; }
        public string ProductCode { get; set; }
        public bool IsRenewable { get; set; }
        public int FirstDuration { get; set; }
        public DateTime? ExpiresOnUtc { get; set; }
    }
}
