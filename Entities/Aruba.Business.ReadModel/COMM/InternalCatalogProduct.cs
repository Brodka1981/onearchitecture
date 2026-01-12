using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class InternalCatalogProduct
    {
        public string ProductCode { get; set; }
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public int CompanyID { get; set; }
        public int? VatRateID { get; set; }
        public decimal? Rate { get; set; }
        public string ProductCategoryCode { get; set; }
        public string ProductCategoryName { get; set; }
        public int? MinQuantity { get; set; }
        public int? MaxQuantity { get; set; }
    }
}
