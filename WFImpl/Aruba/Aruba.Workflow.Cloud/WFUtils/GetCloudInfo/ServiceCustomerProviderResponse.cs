using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.Cloud.WFUtils
{
    public class ServiceCustomerProviderResponse
    {
        public string CustomerCode { get; set; }
        public int UserID { get; set; }
        public string UserExternalID { get; set; }
        public string CountryCode { get; set; }
    }
}
