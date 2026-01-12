using System;
using System.Collections.Generic;
namespace Aruba.Business.ReadModel
{
    public class WFCommContractsSAPFixContractDate_Response
    {
        public List<WFCommContractsSAPFixContractDate_Response_DataProcessed> DataProcessed { get; set; }

        public WFCommContractsSAPFixContractDate_Response()
        {
            DataProcessed = new List<WFCommContractsSAPFixContractDate_Response_DataProcessed>();
        }
    }
    public class WFCommContractsSAPFixContractDate_Response_DataProcessed
    {
        public int? ContractId { get; set; }
        public string ContractCode { get; set; }
        public int? ContractVersionId { get; set; }
        public DateTime? ContractActivationDate { get; set; }
        public DateTime? ContractExpirationDate { get; set; }
        public bool Success { get; set; }
        public string Error  { get; set; }
    }
    public class WFCommContractsSAPFixContractDate_DataProcessed
    {
        public int? ContractId { get; set; }
        public string ContractCode { get; set; }
        public int? ContractVersionId { get; set; }
        public DateTime? ContractActivationDate { get; set; }
        public DateTime? ContractExpirationDate { get; set; }
        public bool Success { get; set; }
        public int? ErrorCode { get; set; }
        public string ErrorDescription { get; set; }

    }
}
