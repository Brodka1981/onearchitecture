using System;

namespace Aruba.Business.ReadModel
{
    public class DeliveryService
    {
        public int ServiceId { get; set; }
        public int? ParentServiceId { get; set; }
        public int CompanyId { get; set; }
        public int CustomerId { get; set; }
        public int ProvisioningTypeId { get; set; }
        public DateTime? ActivatedOnUtc { get; set; }
        public DateTime? ExpiresOnUtc { get; set; }
        public DateTime? DeactivatedOnUtc { get; set; }
        public int ClassOfServiceId { get; set; }
        public int Quantity { get; set; }
        public int ServiceStatusId { get; set; }
        public int? OrderId { get; set; }
    }
}