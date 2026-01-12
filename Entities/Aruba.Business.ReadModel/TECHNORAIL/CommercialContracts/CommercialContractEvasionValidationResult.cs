using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractEvasionValidationResult
    {
        public List<CommercialContractEvasionDedicatedServerActivationValidationResult> DedicatedServersActivationResult { get; set; }
        public List<CommercialContractEvasionColocationActivationValidationResult> ColocationsActivationResult { get; set; }
        public List<CommercialContractEvasionCloudServiceActivationValidationResult> CloudServicesActivationResult { get; set; }
        public List<CommercialContractAssignedResourceAvailabilityValidationResult> CloudResourcesAvailabilityResult { get; set; }
        public List<CommercialContractEvasionCloudServiceMetadataValidationResult> CloudServicesMetadataResult { get; set; }
        public List<CommercialContractEvasionManagedServicesActivationValidationResult> ManagedServicesActivationResult { get; set; }
        public List<CommercialContractManagedAssignedResourceAvailabilityValidationResult> ManagedServicesResourcesAvailabilityResult { get; set; }
        public List<CommercialContractEvasionManagedServicesMetadataValidationResult> ManagedServicesMetadataResult { get; set; }
        public List<CommercialContractEvasionPriceValidationResult> EvasionPricesResult { get; set; }
        public List<CommercialContractEvasionServiceItemEvasionDateValidationResult> ServiceItemsEvasionDateResult { get; set; }
        public List<CommercialContractResourceAssignmentEvasionDateValidationResult> ResourceAssignmentsEvasionDateResult { get; set; }
        public List<CommercialContractEvasionServicesFlexibleValidationResult> ServicesFlexibleEvasionResult { get; set; }
    }
}