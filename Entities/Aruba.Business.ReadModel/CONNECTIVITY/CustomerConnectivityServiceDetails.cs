using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class CustomerConnectivityServiceDetails
    {
        public int ServiceId { get; set; }
        public ServiceTypes ServiceType { get; set; }
        public string ServiceTypeCode { get; set; }
        public bool IsMise { get; set; }
        public bool IsStaticIpv4Included { get; set; }
        public bool IsCgnatEnabled { get; set; }
        public int BillingRateId { get; set; }
        [Sort("ServiceStatus")]
        public ConnectivityServiceStatus ServiceStatus { get; set; }
        public DateTime? ExpireDate { get; set; }
        public DateTime? ActivatedOnUtc { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public string PhoneCountryCode { get; set; }
        public CustomerConnectivityActivationAddress ActivationAddress { get; set; }
        public string IdentificationCode { get; set; }
        public int LoginId { get; set; }
        public int? OrderId { get; set; }
        public decimal? TotalCost { get; set; }
        public decimal? TotalCostWithVat { get; set; }
        public OrderStatus? OrderStatus { get; set; }
        public DateTime? OrderDate { get; set; }
        public DateTime? ActivationAppointmentDate { get; set; }
        public bool AutoRenewEnabled { get; set; }
        public int? AutoRenewFrequency { get; set; }
        public CustomerPaymentDevice PaymentDevice { get; set; }
        public int Duration { get; set; }
        public string StatusReasonCode { get; set; }
        public int? UnpaidAutoRenewOrderId { get; set; }
        public int? UnpaidOrderId { get; set; }
        public DateTime? DeactivationRequestedOnUtc { get; set; }
        public string AreaCode { get; set; }
        public FiberServiceActivationAppointmentStatus FiberServiceActivationAppointmentStatus { get; set; }
        public FiberServiceActivationType FiberServiceActivationType { get; set; }
        public string RouterTypeCode { get; set; }
        public string ProviderDeviceCode { get; set; }
        public string StaticIPv4Address { get; set; }
        public ServiceStatuses StaticIPv4ServiceStatus { get; set; }
        public string StaticIPv6Address { get; set; }
        public ServiceStatuses StaticIPv6ServiceStatus { get; set; }
        public bool HasSddProcessedPayment { get; set; }
        public DateTime? LastProcessedPaymentWithDifferentDeviceOnUtc { get; set; }
        public FiberServiceType FiberServiceType { get; set; }
        public FiberServiceProvider Provider { get; set; }
        public string ProviderCode { get; set; }
        public FiberServiceTechnology Technology { get; set; }
        public string TechnologyCode { get; set; }
        public FiberServiceConnectionType ConnectionType { get; set; }
        public string ConnectionTypeCode { get; set; }
        public string MigrationCode { get; set; }
        public string ReferralCode { get; set; }
        public CustomerDocumentValidationStatus? DocumentStatus { get; set; }
        public CustomerDocumentMISEStatus? DocumentMiseStatus { get; set; }
        public int? MaxDownloadMbps { get; set; }
        public int? MaxUploadMbps { get; set; }
    }
}
