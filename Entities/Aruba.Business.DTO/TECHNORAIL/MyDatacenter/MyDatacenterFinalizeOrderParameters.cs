using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;

namespace Aruba.Business.DTO
{ 
    public class MyDatacenterFinalizeOrderParameters
    {
        public List<MyDatacenterStepResult> OrdersInserted { get; set; }
        public int? ProjectID { get; set; }
        public string BundleCode { get; set; }
        public string BundleCustomerName { get; set; }
        public bool? EnableAutoRenew { get; set; }
    }
}
