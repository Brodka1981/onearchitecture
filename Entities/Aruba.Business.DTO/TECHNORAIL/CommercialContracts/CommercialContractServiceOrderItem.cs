using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CommercialContractServiceOrderItem
    {
        public int ServicesItemsId { get; set; }
        public List<AttributeInfo> Attributes { get; set; }
        public string Description { get; set; }
        public bool IsMasterServiceArticle { get; set; }
        public bool IsBundle { get; set; }
        public decimal Price { get; set; }
        public int ArticleID { get; set; }
        public int? CategoryID { get; set; }
        public int? SubCategoryID { get; set; }
        public int Quantity { get; set; }                
        public int Duration { get; set; }
        public decimal? FuturePrice { get; set; }        
        public bool IsRenew { get; set; }
        public bool IsUnaTantum { get; set; }
        public bool IsDiscount { get; set; }
        public int SalesTypeId { get; set; }
        public string ItemDescription { get; set; }
    }
}
