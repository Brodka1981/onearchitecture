using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractManagedAssignedResourceAvailabilityValidationResult
    {
        public bool IsUsedInCurrentContract { get; set; }

        public bool IsUsedInOtherContract { get; set; }

        public string ResourceCode { get; set; }

        public List<string> ContractServiceNames { get; set; }
    }
}
