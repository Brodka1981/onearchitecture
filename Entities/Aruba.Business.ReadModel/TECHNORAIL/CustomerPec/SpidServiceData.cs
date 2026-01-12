using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class SpidServiceData
    {
        public int ServiceID { get; set; }
        public int? ParentServiceId { get; set; }
        public int? IdServiceState { get; set; }
        public string ServiceStateDesc { get; set; }
        public int? IdentificationTypeId { get; set; }
        public string IdentificationTypeDesc { get; set; }
        public string SpidId { get; set; }
        public int? OTPServiceTypeId { get; set; }
        public string OTPServiceTypeDesc { get; set; }
        public int Duration { get; set; }
        public int? OTPExternalID { get; set; }
        public DateTime? ActivatedDate { get; set; }
        public DateTime? ExpireDate { get; set; }
        public List<CustomerSpidOrder> Orders { get; set; }
        public int? LoginID { get; set; }
        public string Login { get; set; }
        public string SpidIdentityTypes_Descr { get; set; }
        public int? SpidIdentityTypes_Id { get; set; }
        public int? L3ServiceTypeId { get; set; }
        public string L3ServiceTypeDescription { get; set; }
        public int? L3Duration { get; set; }
        public int? L3ExternalId { get; set; }
        public string Description
        {
            get
            {
                string desc = string.Empty;
                if (!String.IsNullOrEmpty(L3ServiceTypeDescription))
                { desc = L3ServiceTypeDescription; }
                if (!String.IsNullOrEmpty(OTPServiceTypeDesc))
                { desc = OTPServiceTypeDesc; }
                if (!String.IsNullOrEmpty(IdentificationTypeDesc))
                { desc = IdentificationTypeDesc; }
                return desc;
            }
        }
        public string EncryptedIdentityId { get; set; }
    }

}
