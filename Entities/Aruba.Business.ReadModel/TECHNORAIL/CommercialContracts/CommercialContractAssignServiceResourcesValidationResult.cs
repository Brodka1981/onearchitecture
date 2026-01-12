using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractAssignServiceResourcesValidationResult
    {
        public List<CommercialContractEvasionCloudServiceActivationValidationResult> ActivationResult { get; set; }
        public List<CommercialContractAssignedResourceAvailabilityValidationResult> AvailabilityResult { get; set; }
    }
}