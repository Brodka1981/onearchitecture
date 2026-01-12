using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class WFAutoSetPayedCommercialContracts_Response
    {
        public List<WFAutoSetPayedCommercialContracts_Response_ContractProcessed> ContractsProcessed { get; set; }

        public WFAutoSetPayedCommercialContracts_Response()
        {
            ContractsProcessed = new List<WFAutoSetPayedCommercialContracts_Response_ContractProcessed>();
        }
    }

    public class WFAutoSetPayedCommercialContracts_Response_ContractProcessed
    {
        public string ContractCode { get; set; }
        public int VersionId { get; set; }
        public CommContractsEvasionStatus FromStatus { get; set; }
        public CommContractsEvasionStatus ToStatus { get; set; }
        public string Error { get; set; }
    }

}
