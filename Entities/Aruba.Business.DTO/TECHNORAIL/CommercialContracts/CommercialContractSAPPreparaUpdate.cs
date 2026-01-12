using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CommercialContractSAPPreparaUpdate : CommercialContract
    {
        public bool ForceNewVersion { get; set; }
        public string ContractStamp { get; set; }
        public List<CommercialContractSAPService> newContractServices { get; set; }
    }
}
