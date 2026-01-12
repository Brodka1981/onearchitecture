using System;

namespace Aruba.Business.ReadModel
{
    public class GetSpidServiceDetailResult
    {
        public int ServiceID { get; set; }
        public Nullable<int> ParentServiceID { get; set; }
        public int CustomerID { get; set; }
        public Nullable<System.DateTime> ActivatedOnUtc { get; set; }
        public Nullable<System.DateTime> ExpiresOnUtc { get; set; }
        public int ServiceStatusID { get; set; }
        public string Statusdesc { get; set; }
        public string Login { get; set; }
        public Nullable<int> LoginID { get; set; }
        public Nullable<int> IdentificationTypeId { get; set; }
        public string Description { get; set; }
        public string SpidID { get; set; }
        public Nullable<int> OTPServiceTypeId { get; set; }
        public string OTPServiceTypeDesc { get; set; }
        public Nullable<int> Duration { get; set; }
        public Nullable<int> OTPExternatID { get; set; }
        public string SpidIdentityTypesDescription { get; set; }
        public Nullable<int> SpidIdentityTypesId { get; set; }
        public Nullable<int> L3ServiceTypeId { get; set; }
        public Nullable<int> L3ExternalId { get; set; }
        public string L3ServiceTypeDesc { get; set; }
        public Nullable<int> DurationL3 { get; set; }
        public string EncryptedIdentityId { get; set; }
    }
}
