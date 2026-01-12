using System;

namespace Aruba.ImportTool.Models
{
    public class ImportNonValueProduct
    {
        public string CategoryCode { get; set; }
        public string ProductCode { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }

        public override string ToString()
        {
            return String.Format("CategoryCode:	{0}, ProductCode: {1}, Description: {2}", CategoryCode, ProductCode, Description);
        }
    }
}