using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class ContractElementDetail
    {
        public DateTime? ActivatedOnUtc { get; set; }
        public DateTime? ExpiresOnUtc { get; set; }
        public DateTime? DeactivatedOnUtc { get; set; }
        public int? ContractElementID { get; set; }
        public int? ContractID { get; set; }
        public int? ParentContractElementID { get; set; }
        public List<int> ProvisioningParamaters { get; set; }
        public int? ProductID { get; set; }
        public int Quantity { get; set; }
        public int? StatusID { get; set; }
        public string Description { get; set; }
        public string ProductVariantCode { get; set; }
    }
}
