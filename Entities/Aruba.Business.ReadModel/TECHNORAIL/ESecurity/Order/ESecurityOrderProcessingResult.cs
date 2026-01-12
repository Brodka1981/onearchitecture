using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class ESecurityOrderProcessingResult
    {
        public ESecurityOrderProcessingStatus Status { get; set; }
        public string ErrorMessage { get; set; }
        public int? ErrorCode { get; set; }
        public int OrderId { get; set; }
        public int? ServiceId { get; set; }
        public string ClassOfServiceDescription { get; set; }
        public int RegistryCustomerId { get; set; }
        public int InitialServiceStatusId { get; set; }
        public int ResultingServiceStatusId { get; set; }
        public string NotificationError { get; set; }
        public bool NotificationSent { get; set; }
    }

    public class ServiceData
    {
        public int ServiceID { get; set; }
        public int GbStorage { get; set; }
        public string Username { get; set; }
        public int? Duration { get; set; }
        public DateTime? ActivatedOn { get; set; }
        public DateTime? ExpiresOn { get; set; }
    }

    public class ESecurityOrderProcessingResultExtended : ESecurityOrderProcessingResult
    {
        public ServiceData serviceData { get; set; }
    }
}
