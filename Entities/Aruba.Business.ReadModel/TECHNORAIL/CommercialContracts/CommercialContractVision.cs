using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractVision
    {
        public string ContractCode { get; set; }
        public int ContractId { get; set; }
        public string SalesOperatorAddress { get; set; }
        public List<CommercialContractVisionService> ContractServices { get; set; }
        public CommercialContractVisionVersion PreviousVersion { get; set; }
        public CommercialContractVisionVersion CurrentVersion { get; set; }
    }
}