using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class CommercialContractServiceAssignedResources
    {
        public List<CommercialContractServiceItemAssignedResource> AssignedResources { get; set; }

        public int LoginId { get; set; }

        public int ContractId { get; set; }

        public int ContractVersionId { get; set; }

        public int ContractServiceId { get; set; }
    }
}