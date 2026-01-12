using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class DiscountApplied
    {
        public bool IsTotalDiscount { get; set; }
        public string DiscountProductCode { get; set; }
        public string DiscountProductName { get; set; }
        public int? DiscountArticleId { get; set; }
        public decimal DiscountAmount { get; set; }
        public int DiscountedArticleId { get; set; }

    }
}
