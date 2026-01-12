using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class OPImportSpidCustomerRequest
    {
        public SpidImportDemographicData CustomerData { get; set; }
        public List<ContractConsensus> Contracts { get; set; }
        public bool SendMailNewCustomerCredentials { get; set; }
        public bool UseCustomTemplateForNotifications { get; set; }
    }

}
