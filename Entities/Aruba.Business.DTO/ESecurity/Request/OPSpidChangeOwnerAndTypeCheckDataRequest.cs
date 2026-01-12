using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.ESecurity.Request
{
    public class OPSpidChangeOwnerAndTypeCheckDataRequest
    {
        public SpidImportDemographicData NewCustomerData { get; set; }
        public IdentityService NewIdentityService { get; set; }
        public List<ContractConsensus> Contracts { get; set; }
        public string RequestClientIp { get; set; }


    }
}
