using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class Office365Order
    {
        public Office365Order()
        {
            this.Articles = new List<ArticleInfo>();
        }

        public string VoucherCode { get; set; }
        public int? CustomerId { get; set; }
        public int OrderProductID { get; set; }
        public List<ArticleInfo> Articles { get; set; }
        public decimal OrderVatRate { get; set; }       
        public int? Office365Id { get; set; }
        public decimal? TotalAmount { get; set; }
    }
}
