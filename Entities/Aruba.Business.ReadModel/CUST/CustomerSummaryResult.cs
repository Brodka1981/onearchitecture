using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CustomerSummaryResult
    {
        //public int CustomerID { get; set; }
        public string CustomerCode { get; set; }
        public List<ProductFamily> ProductFamilies { get; set; }
    }
}