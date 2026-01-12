using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractServiceArticleCompatibilityRule
    {
        public int? CategoryId { get; set; }
        public int? SubCategoryId { get; set; }
        public int? ServiceArticleId { get; set; }
        public int? CompatibilityCategoryId { get; set; }
        public int? CompatibilitySubCategoryId { get; set; }
        public int? CompatibilityArticleId { get; set; }
    }
}
