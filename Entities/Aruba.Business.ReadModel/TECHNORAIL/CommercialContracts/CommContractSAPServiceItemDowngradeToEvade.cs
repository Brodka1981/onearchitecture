using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CommContractSAPServiceItemDowngradeToEvade
    {
        public int? CommContractsID { get; set; }
        public string ContractCode { get; set; }
        public int? CommContractsVersionID { get; set; }
        public DateTime? NextRenewServiceDate { get; set; }
        public DateTime? ContractEffectiveDate { get; set; }
        public DateTime? ContractExpirationDate { get; set; }
        public string StatoContratto { get; set; }
        public bool? HasCloudServices { get; set; }
        public bool? IsFullyEvaded { get; set; }
        public bool? NegotiationInProgress { get; set; }
        public int? ServiceContractsVersion { get; set; }
        public int? CommContractsServicesTypesID { get; set; }
        public int? CommContractsServicesID { get; set; }
        public int? CommContractsServicesItemsID { get; set; }
        public bool? IsUpgraded { get; set; }
        public bool? IsDowngraded { get; set; }
        public bool? IsDeleted { get; set; }

    }
}
