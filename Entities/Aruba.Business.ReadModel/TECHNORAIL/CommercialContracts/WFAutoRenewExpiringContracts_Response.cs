using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
   
    public class WFAutoRenewExpiringContracts_Response
    {
        public List<WFAutoRenewExpiringContracts_Response_ContractProcessed> ContractsProcessed { get; set; }
        public List<WFAutoRenewExpiringContracts_Response_ContractMigrationProcessed> ContractMigrationsProcessed { get; set; }

        public WFAutoRenewExpiringContracts_Response()
        {
            ContractsProcessed = new List<WFAutoRenewExpiringContracts_Response_ContractProcessed>();
            ContractMigrationsProcessed = new List<WFAutoRenewExpiringContracts_Response_ContractMigrationProcessed>();
        }
    }

    public class WFAutoRenewExpiringContracts_Response_ContractProcessed
    {
        public string ContractCode { get; set; }
        public bool RenewResult { get; set; }
        public DateTime ExpiringDate { get; set; }
        public string Error { get; set; }
    }

    public class WFAutoRenewExpiringContracts_Response_ContractMigrationProcessed
    {
        public string ContractCode { get; set; }
        public bool Success { get; set; }
        public string Error { get; set; }
    }
}