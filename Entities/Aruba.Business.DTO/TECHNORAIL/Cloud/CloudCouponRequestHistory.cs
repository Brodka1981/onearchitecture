using System;

namespace Aruba.Business.DTO.TECHNORAIL.Cloud
{
    public class CloudCouponRequestHistory
    {
        public DateTime RequestDate { get; set; }
        public string RootCompanyPrefixCode { get; set; }
        public string Applicant { get; set; }
        public string VatNumberTaxID { get; set; }
        public string MobileNumber { get; set; }
        public string EmailAddress { get; set; }
        public string VoucherCode { get; set; }
        public string Operator { get; set; }
        public bool VoucherSent { get; set; }
        public string ResultMessage { get; set; }
    }
}
