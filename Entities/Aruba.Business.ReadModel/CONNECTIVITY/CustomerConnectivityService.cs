using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class CustomerConnectivityService
    {
        public int ServiceId { get; set; }
        public ServiceTypes ServiceType { get; set; }
        public string ServiceTypeCode { get; set; }
        public bool IsMise { get; set; }
        [Sort("ServiceStatus")]
        public ConnectivityServiceStatus ServiceStatus { get; set; }
        public DateTime? ExpireDate { get; set; }
        public CustomerConnectivityActivationAddress ActivationAddress { get; set; }
        public string IdentificationCode { get; set; }
        public int LoginId { get; set; }
        public OrderInfo UnpaidOrder { get; set; }
        public DateTime? ActivationAppointmentDate { get; set; }
        public bool AutoRenewEnabled { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime? DeactivationRequestedOnUtc { get; set; }
        public string StatusReasonCode { get; set; }
        public FiberServiceActivationAppointmentStatus FiberServiceActivationAppointmentStatus { get; set; }
        public FiberServiceActivationType FiberServiceActivationType { get; set; }
        public string RouterTypeCode { get; set; }
        public string ProviderDeviceCode { get; set; }
        public FiberServiceType FiberServiceType { get; set; }
        public CustomerDocumentValidationStatus? DocumentStatus { get; set; }
        public CustomerDocumentMISEStatus? DocumentMiseStatus { get; set; }
    }
}
