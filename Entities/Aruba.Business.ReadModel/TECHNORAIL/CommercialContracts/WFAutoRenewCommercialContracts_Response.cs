using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class WFAutoRenewOrdersCommercialContracts_Response
    {
        public List<WFAutoRenewCommercialContracts_Response_ContractProcessed> ContractsProcessed { get; set; }
        public List<WFAutoRenewCommercialContracts_Response_ContractProcessed> ContractMigrationsProcessed { get; set; }

        public WFAutoRenewOrdersCommercialContracts_Response()
        {
            ContractsProcessed = new List<WFAutoRenewCommercialContracts_Response_ContractProcessed>();
            ContractMigrationsProcessed = new List<WFAutoRenewCommercialContracts_Response_ContractProcessed>();
        }
    }

    public class WFAutoRenewCommercialContracts_Response_ContractProcessed
    {
        public string ContractCode { get; set; }        
        public bool Success { get; set; }   
        public string Error { get; set; }
    }
}