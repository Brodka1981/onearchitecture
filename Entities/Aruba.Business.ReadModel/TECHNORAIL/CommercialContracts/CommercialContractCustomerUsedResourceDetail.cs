using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractCustomerUsedResourceDetail
    {
        public string ContractCode { get; set; }
        public int CommContractsID { get; set; }
        public int CommContractsVersionID { get; set; }
        public string ResourceCode { get; set; }
        public string Description { get; set; }
        public int Quantity { get; set; }
        public bool IsOneTime { get; set; }
        public bool IsDeprovisioned { get; set; }
        public bool IsActive { get; set; }
        public bool IsToActivate { get; set; }
        public bool IsDisabled { get; set; }
        public bool IsToDisable { get; set; }
        public bool IsExternal { get; set; }        
    }
}
