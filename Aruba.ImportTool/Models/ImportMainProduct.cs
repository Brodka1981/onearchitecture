using System;

namespace Aruba.ImportTool.Models
{
    public class ImportMainProduct
    {
        public int? ProductID { get; set; }
        public string ProductCode { get; set; }
        public string Name { get; set; }
        public int? VatRateID { get; set; }
        public int? CompanyID { get; set; }
        public int? ProductCategoryID { get; set; }
        public string ProductCategoryCode { get; set; }
        public string DisplayName { get; set; }
        public decimal Price { get; set; }
        public int OldArticleId { get; set; }
        public int OldArticleIdManaged { get; set; }
        public int OldArticleIdWebMatrix { get; set; }

        public override string ToString()
        {
            return String.Format("CategoryCode:	{0}, ProductCode: {1}, Name: {2}", ProductCategoryCode, ProductCode, Name);
        }
    }
}