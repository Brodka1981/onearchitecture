using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractServiceTypeCategoryPair
    {
        public CommercialContractServiceType ServiceType { get; set; }

        public int? CategoryID { get; set; }

        public int? SubcategoryID { get; set; }
    }
}