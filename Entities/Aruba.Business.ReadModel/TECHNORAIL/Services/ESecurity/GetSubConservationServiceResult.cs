using System;

namespace Aruba.Business.ReadModel
{
    public class GetSubConservationServiceResult
    {
        public int ServiceID { get; set; }
        public int? ParentServiceID { get; set; }
        public int CompanyID { get; set; }
        public int CustomerID { get; set; }
        public int? LoginID { get; set; }
        public string Login { get; set; }
        public int ProvisioningTypeID { get; set; }
        public DateTime? ActivatedOnUtc { get; set; }
        public DateTime? ExpiresOnUtc { get; set; }
        public DateTime? DeactivatedOnUtc { get; set; }
        public int ClassOfServiceID { get; set; }
        public int Quantity { get; set; }
        public int ServiceStatusID { get; set; }
        public int? OrderID { get; set; }
        public DateTime? SuspendedOnUtc { get; set; }
        public int NClasses { get; set; }
        public int NGBStorage { get; set; }
        public int NUsers { get; set; }
        public int NArchives { get; set; }
        public string PECAddress { get; set; }
        public string UserName { get; set; }
        public int? Duration { get; set; }
    }
}
