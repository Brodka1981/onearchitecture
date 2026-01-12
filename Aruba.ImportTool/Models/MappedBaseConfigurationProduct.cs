using System;

namespace Aruba.ImportTool.Models
{
    public class MappedBaseConfigurationProduct
    {
        public string MainProductCode { get; set; }
        public string ProductCode { get; set; }
        public int Quantity { get; set; }
        public ImportCatalogRule CatalogRule { get; set; }

        public override string ToString()
        {
            return String.Format("MainProductCode: {0}, ProductCode: {1}", MainProductCode, ProductCode);
        }
    }
}