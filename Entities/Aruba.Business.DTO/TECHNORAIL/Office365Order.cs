using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class Office365Order
    {
        public Office365Order()
        {
            this.Articles = new List<ArticleInfo>();
        }

        public int? CustomerId { get; set; }
        public int OrderProductID { get; set; }
        public List<ArticleInfo> Articles { get; set; }
        public int OrderVatRate { get; set; }       
        public int? Office365Id { get; set; }        
    }
}
