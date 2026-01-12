using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class MyDatacenterOrder
    {
        public string BrandCode { get; set; }
        public string VoucherCode { get; set; }
        public int? PaymentID { get; set; }
        public int? RenewProjectId { get; set; }
        public int? ProjectID { get; set; }
        public string ProjectName { get; set; }
        public bool? EnableAutoRenew { get; set; }
        public string BundleCode { get; set; } = "";

        public bool IsFirstMultiOrder { get { return this.ModuleOrders.All(o => o.ServiceID.HasValue == false); } }

        public List<LegalContractSignature> ContractSignatures { get; set; }
        public CustomerInvoiceIdentity CustomerInvoiceIdentity { get; set; }
        public List<MyDatacenterModuleOrder> ModuleOrders { get; set; }
    }
}
