using System;
using System.Collections.Generic;

namespace Aruba.Business.DTO.Voucher
{
    public class PromotionalVoucherRequest
    {
        public string RefCode { get; set; }
        public DateTime ValidityBeginUtc { get; set; }
        public DateTime ValidityEndUtc { get; set; }
        public string ProductFamilyCode { get; set; }
        public string CompanyCode { get; set; }
        public string ArticleCode { get; set; }
    }

}

