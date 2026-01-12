using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class FiberOrderResult
    {
        public int? CurrentPage { get; set; }
        public int TotalRecord { get; set; }
        public List<FiberOrder> Orders { get; set; }
    }

    public class FiberOrder
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime? ActivatedOnUtc { get; set; }
        public int ServiceId { get; set; }
        public string ContactLastName { get; set; }
        public string Login { get; set; }
        public bool Canceled { get; set; }
        public bool Paid { get; set; }
        public int? PaymentType { get; set; }
        public bool Active { get; set; }
        public string RouterTypeCode { get; set; }
        public string AreaCode { get; set; }
        public FiberServiceType FiberServiceType { get; set; }
        public FiberServiceOrderType OrderType { get; set; }
        public ConnectivityServiceStatus ConnectivityStatus { get; set; }
        public ServiceStatuses InternalStatus { get; set; }
        public FiberServiceActivationType ActivationType { get; set; }
        public string DescrAnagrafica { get; set; }
        public DateTime? ActivationRequestedOnUtc { get; set; }
        public DateTime? ActivationAppointmentDate { get; set; }
        public bool HasStaticIPV4 { get; set; }
        public ServiceStatuses? VoiceStatus { get; set; }
        public DateTime? DeactivatedOnUtc { get; set; }
        public FiberServiceProvider Provider { get; set; }
        public FiberServiceConnectionType ConnectionType { get; set; }
        public FiberServiceVoiceActivationType FiberServiceVoiceActivationType { get; set; }
        public SubjectLegalType CustomerType { get; set; }
        public string RadiusProfileCode { get; set; }
        public int? MaxDownloadMbps { get; set; }
        public int? MaxUploadMbps { get; set; }
        public string MiseVoucherCode { get; set; }
        public DateTime? MiseVoucherRequestDate { get; set; }
        public string ActivationProvinceCode { get; set; }
        public string Kit { get; set; }
        public string ActivationWorkOrderCodeOLO { get; set; }
        public string OFResourceId { get; set; }
        public int? Svlan { get; set; }
        public string Pop { get; set; }
        public FiberServiceOrderCustomerType FiberServiceOrderCustomerType { get; set; }
        public FiberServiceDeactivationReason? FiberServiceDeactivationReason { get; set; }
    }
}