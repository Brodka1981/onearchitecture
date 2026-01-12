using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractItemSubstitutionLookup
    {
        public List<CommercialContractCategoryInfo> Categories { get; set; }

        public List<CommercialContractSubcategoryInfo> Subcategories { get; set; }
        
        public List<CommercialContractServiceArticleCompatibilityRule> ServiceArticleCompatibilityRule { get; set; }
    }
}