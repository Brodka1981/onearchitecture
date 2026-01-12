using System;
using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class FiberService
    {
        public int CompanyId { get; set; }
        public ProvisioningType ProvisioningType { get; set; }
        public ClassOfService ClassOfService { get; set; }
        public string PriceListCode { get; set; }
        public int OrderID { get; set; }
        public int CustomerID { get; set; }
        public int LoginID { get; set; }
        public string Login { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public string FiberServiceTypeCode { get; set; }
        public ConnectivityServiceStatus ConnectivityStatus { get; set; }
        public ServiceStatus InternalStatus { get; set; }
        public int Duration { get; set; }
        public string ContactFirstName { get; set; }
        public string ContactLastName { get; set; }
        public string ContactPhoneNumber { get; set; }
        public string ContactPhoneCountryCode { get; set; }
        public string ActivationBuildingId { get; set; }
        public long? ActivationEgonAddressNumberId { get; set; }
        public string ActivationCity { get; set; }
        public string ActivationAddress { get; set; }
        public string ActivationAddressNumber { get; set; }
        public string ActivationProvinceCode { get; set; }
        public string ActivationZipCode { get; set; }
        public string ActivationIstatCode { get; set; }
        public DateTime ActivationAppointmentDate { get; set; }
        public FiberServiceActivationAppointmentStatus ActivationAppointmentStatus { get; set; }
        public string POP { get; set; }
        public string RouterTypeCode { get; set; }
        public string SupportTypeCode { get; set; }
        public string ActivationBillingTypeCode { get; set; }
        public FiberServiceActivationType ActivationType { get; set; }
        public string AreaCode { get; set; }
        public FiberServiceConnectionType ConnectionType { get; set; }
        public FiberServiceConnectionTypeVariant? ConnectionTypeVariant { get; set; }
        public decimal? EstimatedDownloadMbps { get; set; }
        public decimal? EstimatedUploadMbps { get; set; }
    }
}