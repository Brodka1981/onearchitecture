using System;
using System.Collections.Generic;

//Mappato sulla tabella arubadelivery.services
namespace Aruba.Business.ReadModel
{
    public class GetSpidIdentityServiceResult
    {
        public int ServiceID { get; set; }
        public int? ParentServiceID { get; set; }
        public int CompanyID { get; set; }
        public int CustomerID { get; set; }
        public int ProvisioningTypeID { get; set; }
        public DateTime? ActivatedOnUtc { get; set; }
        public DateTime? ExpiresOnUtc { get; set; }
        public DateTime? DeactivatedOnUtc { get; set; }
        public int ClassOfServiceID { get; set; }
        public int Quantity { get; set; }
        public int ServiceStatusID { get; set; }
        public int? OrderID { get; set; }
        public DateTime? SuspendedOnUtc { get; set; }
        public int SpidIdentificationTypeId { get; set; }
        public string SpidIdentificationTypeCode { get; set; }
        public string SpidIdentificationTypeDescription { get; set; }
        public string SpidIdentityTypeCode { get; set; }
        public string SpidIdentityTypeDescription { get; set; }
        public string SpidIdentityId { get; set; }
        public string SpidEncryptedIdentityId { get; set; }
        public string SpidSubAccountName { get; set; }
        public string SpidSubAccountParentIdentityId { get; set; }
        public bool SpidIdentityIsRenewable { get; set; }
        public IEnumerable<GetSpidOtpServiceResult> OtpServices { get; set; }
        public IEnumerable<GetSpidL3ServiceResult> L3Services { get; set; }
    }
}
