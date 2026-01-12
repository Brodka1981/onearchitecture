using System;
using System.Collections.Generic;

namespace Aruba.Business.DTO.Voucher
{
    public class VoucherTemplateInfo
    {
        /// <summary>
        /// Because on MO can be multiple Product Families
        /// </summary>
        public List<string> ProductFamilyCodes { get; set; }
        /// <summary>
        /// Company code
        /// </summary>
        public string Company { get; set; }
        /// <summary>
        /// Template validity
        /// </summary>
        public DateTime ValidityDate { get; set; }
    }
}
