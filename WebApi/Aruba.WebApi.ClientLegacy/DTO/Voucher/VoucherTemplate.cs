using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Business.DTO.Voucher
{
    public class VoucherTemplate
    {
        public int? ID { get; set; }
        public string Description { get; set; }
        public string CompanyCode { get; set; }
        public DateTime ValidityBeginUtc { get; set; }
        public DateTime ValidityEndUtc { get; set; }
        public Voucher Voucher { get; set; }

        public List<TemplateProductFamilyRule> ProductFamilyRules { get; set; }

    }

    public class TemplateProductFamilyRule : IEquatable<TemplateProductFamilyRule>
    {
        //public int ID { get; set; }
        public string ProductFamilyCode { get; set; }
        public bool Allow { get; set; }

        public bool Equals(TemplateProductFamilyRule other)
        {
            if (Object.ReferenceEquals(other, null)) return false;
            if (Object.ReferenceEquals(this, other)) return true;

            return this.Allow == other.Allow && this.ProductFamilyCode == other.ProductFamilyCode;
        }

        public override int GetHashCode()
        {
            return ProductFamilyCode.GetHashCode() ^ Allow.GetHashCode();
        }
    }

    public class GetNrTemplatesByFamilyAndValidityRequest
    {
        public string ProductFamily { get; set; }
        public DateTime ValidityBegin { get; set; }
        public DateTime ValidityEnd { get; set; }
    }
}
