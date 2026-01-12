using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractMigrationConditions
    {
        public List<string> ContractsToMigrate { get; set; }
        public List<string> ContractsToEvade { get; set; }
        public List<string> ContractsToExpire { get; set; }
        public List<string> ContractsToDeprovision { get; set; }
        public bool IsCloudAccountMigrationNeeded { get; set; }
        public bool IsIncomingCloudMigrationPending { get; set; }
        public List<CommercialContractCustomerUsedResourceDetail> ExtraResources { get; set; }
        public List<CommercialContractCustomerUsedResourceDetail> ContractsToDeprovisionDetails { get; set; }
       
    }
}