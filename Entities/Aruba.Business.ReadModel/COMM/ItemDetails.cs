using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class ItemDetails
    {
        public int ItemID { get; set; }
        public int? OrderID { get; set; }
        public int? ArticleID { get; set; }
        public string ArticleDescription { get; set; }
        public int? SaleAreaID { get; set; }
        public int? AnagFatID { get; set; }
        public decimal? Cost { get; set; }
        public decimal? FutureCost { get; set; }
        public int Duration { get; set; }
        public int Quantity { get; set; }
        public int? LinkID { get; set; }
        public int? SaleTypeID { get; set; }
        public int? OrderedPackageID { get; set; }
    }
}
