using System;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractEvasionServiceItemEvasionDateValidationResult
    {
        public int ContractServiceId { get; set; }
        public string ContractServiceName { get; set; }
        public int ContractServiceItemId { get; set; }
        public string ContractServiceItemName { get; set; }
        public DateTime MinimalEvasionDate { get; set; }
    }
}