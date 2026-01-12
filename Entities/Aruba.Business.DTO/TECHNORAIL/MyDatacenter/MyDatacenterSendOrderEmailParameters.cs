using Aruba.Business.ReadModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class MyDatacenterSendOrderEmailParameters
    {
        public int? RenewProjectId { get; set; }
        public string RenewProjectName { get; set; }
        public string MultiOrderID { get; set; }
        public List<MyDatacenterStepResult> Orders { get; set; }
        public int CustomerID { get; set; }
        public decimal OrderVatValue { get; set; }
        public List<MyDatacenterModule> NotRenewedModules { get; set; }

        public string BundleCode { get; set; }
        public string BundleCustomerName { get; set; }

    }
}
