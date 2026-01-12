using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class TechnorailArticleInfo
    {        
        public int ArticleId { get; set; }
        public int? CategoryId { get; set; }
        public int? SubCategoryId { get; set; }
        public string DescriptionFullArt { get; set; }
        public string DescriptionArt { get; set; }
        public string Code { get; set; }
        public decimal? Costo { get; set; }
        public decimal? SalePrice { get; set; }
        public decimal? RentPrice { get; set; }
        public decimal? ActivationRentPrice { get; set; }
        public decimal? ActivationSalePrice { get; set; }
        
    }
}
