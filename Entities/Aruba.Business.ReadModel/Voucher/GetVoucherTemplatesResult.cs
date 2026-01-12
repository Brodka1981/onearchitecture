using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel.Voucher
{
    public class Template
    {
        public int ID { get; set; }
        public int VoucherID { get; set; }
        public string Description { get; set; }
        public string CompanyCode { get; set; }
        public DateTime ValidityBeginUtc { get; set; }
        public DateTime ValidityEndUtc { get; set; }

        public bool Deleted { get; set; }
        public string DeletedBy { get; set; }
        public DateTime? DeletedOnUtc { get; set; }

        public virtual List<TemplateProductFamilyRule> TemplateProductFamilyRules { get; set; }
    }

    public class GetTemplatesResult
    {
        public List<Template> Templates { get; set; }
    }

    public class TemplateProductFamilyRule
    {
        public string ProductFamilyCode { get; set; }
        public bool Allow { get; set; }
    }

}
