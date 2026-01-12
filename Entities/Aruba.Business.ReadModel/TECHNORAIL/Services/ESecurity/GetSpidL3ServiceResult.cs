using System;

namespace Aruba.Business.ReadModel
{
    public class GetSpidL3ServiceResult
    {
        public int ServiceID { get; set; }
        public int? ParentServiceID { get; set; }
        public int CompanyID { get; set; }
        public int CustomerID { get; set; }
        public int? CredentialID { get; set; }
        public int ProvisioningTypeID { get; set; }
        public DateTime? ActivatedOnUtc { get; set; }
        public DateTime? ExpiresOnUtc { get; set; }
        public DateTime? DeactivatedOnUtc { get; set; }
        public int ClassOfServiceID { get; set; }
        public int Quantity { get; set; }
        public int ServiceStatusID { get; set; }
        public int? OrderID { get; set; }
        public DateTime? SuspendedOnUtc { get; set; }
        public string SpidL3Code { get; set; }
        public int SpidL3Duration { get; set; }
        public int SpidL3Quantity { get; set; }
        public int SpidL3ServiceTypeId { get; set; }
        public string SpidL3Description { get; set; }
        public string SerialSmartCard { get; set; }

    }
}
