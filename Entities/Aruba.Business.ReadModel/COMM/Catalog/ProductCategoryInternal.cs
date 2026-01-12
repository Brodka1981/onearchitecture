using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ProductCategoryInternal
    {
        public int ProductCategoryID { get; set; }
        public string ProductCategoryCode { get; set; }
        public string ProductCategoryCodeCI { get { return ProductCategoryCode.ToUpperInvariantSmart(); } }
        public string ProductCategoryName { get; set; }
        public int? ParentCategoryID { get; set; }
        public string CompanyCode { get; set; }
        public string CompanyCodeCI { get { return CompanyCode.ToUpperInvariantSmart(); } }
        public Dictionary<string, int?> OrderIndexByBrandCode { get; set; }
    }
}