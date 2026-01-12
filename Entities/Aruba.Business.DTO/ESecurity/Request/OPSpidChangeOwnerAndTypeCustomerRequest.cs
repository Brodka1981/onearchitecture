using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.ESecurity.Request
{
    public class OPSpidChangeOwnerAndTypeCustomerRequest
    {
        public SpidImportDemographicData CustomerData { get; set; }
        public List<ContractConsensus> Contracts { get; set; }
        public bool SendMailNewCustomerCredentials { get; set; }
        public bool UseCustomTemplateForNotifications { get; set; }
    }
}
