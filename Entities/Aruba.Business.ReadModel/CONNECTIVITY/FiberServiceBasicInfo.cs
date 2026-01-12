using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceBasicInfo
    {
        public int ServiceId { get; set; }
        public string ContactFirstName { get; set; }
        public string ContactLastName { get; set; }
        public string Login { get; set; }
        public string RouterTypeCode { get; set; }
        public string AreaCode { get; set; }
        public string CosCode { get; set; }
        public DateTime? ActivatedOnUtc { get; set; }
        public FiberServiceType FiberServiceType { get; set; }
        public ConnectivityServiceStatus ConnectivityStatus { get; set; }
        public ServiceStatuses InternalStatus { get; set; }
        public FiberServiceActivationType ActivationType { get; set; }
        public FiberServiceActivationType ActivationTypeId { get; set; }
        public DateTime? ActivationRequestedOnUtc { get; set; }
        public DateTime? ActivationAppointmentDate { get; set; }
        public bool HasStaticIPV4 { get; set; }
        public ServiceStatuses? VoiceStatus { get; set; }
        public DateTime? DeactivatedOnUtc { get; set; }
        public FiberServiceProvider Provider { get; set; }
        public FiberServiceConnectionType ConnectionType { get; set; }
        public FiberServiceVoiceActivationType FiberServiceVoiceActivationType { get; set; }
        public string RadiusProfileCode { get; set; }
        public int? MaxDownloadMbps { get; set; }
        public int? MaxUploadMbps { get; set; }
        public string MiseVoucherCode { get; set; }
        public DateTime? MiseVoucherRequestDate { get; set; }
        public string ActivationProvinceCode { get; set; }
        public string OFResourceId { get; set; }
        public string Pop { get; set; }
        public string Kit { get; set; }
        public int? Svlan { get; set; }
        public string ActivationWorkOrderCodeOLO { get; set; }
        public FiberServiceOrderCustomerType FiberServiceOrderCustomerType { get; set; }
        public string FWe2eId { get; set; }
        public FiberServiceDeactivationReason? FiberServiceDeactivationReason { get; set; }
    }
}