using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.Cloud.WFUtils
{
    public class GetCustomerRequest
    {
        public int UserID { get; set; }
        public int CompanyID { get; set; }
        public string CompanyPrefixCode { get; set; }
    }
}
