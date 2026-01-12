using System;

namespace Aruba.ImportTool.Models
{
    public class ImportProductCategory
    {
        public int? ProductCategoryID { get; set; }
        public string ProductCategoryCode { get; set; }
        public string Name { get; set; }
        public int? ParentCategoryID { get; set; }
        public string ParentCategoryCode { get; set; }
        public int? CompanyID { get; set; }

        public override string ToString()
        {
            return String.Format("ProductCategoryCode: {0}, Name: {1}, ParentCategoryCode: {2}", ProductCategoryCode, Name, ParentCategoryCode);
        }
    }
}