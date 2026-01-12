using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class FiberService
    {
        public int ServiceID { get; set; }
        public int CustomerID { get; set; }
        public int LoginID { get; set; }
        public string Login { get; set; }
        public DateTime? ActivationRequestedOnUtc { get; set; }
        public DateTime? ActivationOrderConfirmedOnUtc { get; set; }
        public DateTime? ActivatedOnUtc { get; set; }
        public DateTime? ExpiresOnUtc { get; set; }
        public DateTime? DeactivationRequestedOnUtc { get; set; }
        public DateTime? DeactivatedOnUtc { get; set; }
        public string PriceListCode { get; set; }
        public ServiceStatuses InternalStatus { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public DateTime? SuspendedOnUtc { get; set; }
        public FiberServiceProvider Provider { get; set; }
        public string ProviderCode { get; set; }
        public FiberServiceTechnology Technology { get; set; }
        public string TechnologyCode { get; set; }
        public FiberServiceConnectionType ConnectionType { get; set; }
        public string ConnectionTypeCode { get; set; }
        public FiberServiceConnectionTypeVariant? ConnectionTypeVariant { get; set; }
        public string ConnectionTypeVariantCode { get; set; }
        public int FiberServiceTypeId { get; set; }
        public FiberServiceType FiberServiceType { get; set; }
        public string FiberServiceTypeCode { get; set; }
        public string FiberServiceTypeDescription { get; set; }
        public bool IsMise { get; set; }
        public ConnectivityServiceStatus ConnectivityStatus { get; set; }
        public FiberServiceActivationType ActivationType { get; set; }
        public int Duration { get; set; }
        public string ContactFirstName { get; set; }
        public string ContactLastName { get; set; }
        public PhoneNumber ContactPhoneNumber { get; set; }
        public string ContactPhoneCountryCode { get; set; }
        public int? FirstOrderId { get; set; }
        public string ActivationBuildingId { get; set; }
        public long? ActivationEgonAddressNumberId { get; set; }
        public string ActivationCity { get; set; }
        public string ActivationAddress { get; set; }
        public string ActivationAddressNumber { get; set; }
        public string ActivationZipCode { get; set; }
        public string ActivationIstatCode { get; set; }
        public string ActivationProvinceCode { get; set; }
        public DateTime ActivationAppointmentDate { get; set; }
        public FiberServiceActivationAppointmentStatus ActivationAppointmentStatus { get; set; }
        public string MigrationCode { get; set; }
        public string CosCode { get; set; }
        public string OFResourceId { get; set; }
        public string OFServiceId { get; set; }
        public string FWe2eId { get; set; }
        public string OFRouterId { get; set; }
        public string OFProfile { get; set; }
        public string RadiusProfile { get; set; }
        public int? ProfileId { get; set; }
        public string Pop { get; set; }
        public string Kit { get; set; }
        public int? Uvlan { get; set; }
        public int? Svlan { get; set; }
        public int? Cvlan { get; set; }
        public int? RadiusUserId { get; set; }
        public string SupportTypeCode { get; set; }
        public string SupportOFServiceName { get; set; }
        public string RouterTypeCode { get; set; }
        public string RouterOFDeviceType { get; set; }
        public string ActivationBillingTypeCode { get; set; }
        public string ActivationMainProductCode { get; set; }
        public string ActivationExtraProductCode { get; set; }
        public FiberServiceAdditionalDeliveryStatus? RouterDeliveryStatus { get; set; }
        public FiberServiceAdditionalDeliveryStatus? SupportDeliveryStatus { get; set; }
        public FiberServiceAdditionalDeliveryStatus? CustomInstallationDeliveryStatus { get; set; }
        public int? RouterDeliveryResultId { get; set; }
        public int? SupportDeliveryResultId { get; set; }
        public int? CustomInstallationDeliveryResultId { get; set; }
        public int? CustomInstallationOrderId { get; set; }
        public DateTime? PostDeliveryCheckOnUtc { get; set; }
        public bool IsPostDeliveryCheckPerformed { get; set; }
        public bool IsAutoSuspensionEnabled { get; set; }
        public bool IsAutoDeactivationEnabled { get; set; }
        public bool AutoSuspensionRequested { get; set; }
        public bool AutoDeactivationRequested { get; set; }
        public bool IsDeactivationPending { get; set; }
        public int? PendingRenewOrderId { get; set; }
        public int? ActivationWorkOrderId { get; set; }
        public int? FirstOrderAdditionalInfoId { get; set; }
        public int? ServiceCustomerDocumentId { get; set; }
        public DateTime? MigratedOutOnUtc { get; set; }
        public int? ActivatingMigrationId { get; set; }
        public int? DeactivatingMigrationId { get; set; }
        public string AreaCode { get; set; }
        public int? StaticIpv4AdditionalServiceId { get; set; }
        public ServiceStatuses StaticIpv4ServiceStatus { get; set; }
        public int? StaticIpv6AdditionalServiceId { get; set; }
        public ServiceStatuses StaticIpv6ServiceStatus { get; set; }
        public int? VoiceAdditionalServiceId { get; set; }
        public FiberServiceVoiceActivationType? VoiceServiceActivationType { get; set; }
        public ServiceStatuses VoiceServiceStatus { get; set; }
        public bool EnableStopGo { get; set; }
        public bool VoiceIncluded { get; set; }
        public bool IsStaticIpv4Included { get; set; }
        public FiberServiceVoiceProvisioningStatus? VoiceProvisioningStatus { get; set; }
        public FiberServiceOrderCustomerType FiberServiceOrderCustomerTypeId { get; set; }
        public FiberServiceSuspensionReason? SuspensionReason { get; set; }
        public FiberServiceDeactivationReason? DeactivationReason { get; set; }
        public string OrderVatRateCode { get; set; }

        // these properties are redundant and should not be used
        // ideally they should be removed after confirming that are not used by external systems (private.ws.aruba.it?)
        public int CompanyID { get; set; } // constant (1), not used
        public int ProvisioningTypeID { get; set; } // constant, not used
        public int ClassOfServiceID { get; set; } // constant, not used
        public string ClassOfServiceName { get; set; } // constant, not used
        public int Quantity { get; set; } // constant (1), not used
        public int? OrderID { get; set; } // duplicated with misleading name, FirstOrderId should be used instead
        public DateTime? FirstOrderDate { get; set; } // duplicated with misleading name, CreatedOnUtc should be used instead
        public int? LastOrderId { get; set; } // not used
        public int? AutoRenewFrequency { get; set; } // duplicated with misleading name, Duration should be used instead

        public DateTime? ContractRenewDate { get; set; }
    }
}