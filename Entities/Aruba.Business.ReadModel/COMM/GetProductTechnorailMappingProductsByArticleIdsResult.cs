using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.COMM
{
    public class GetProductTechnorailMappingProductsByArticleIdsResult
    {
        public int ProductId { get; set; }
        public string ProductCode { get; set; }
        public int TechnorailId { get; set; }
        public string ProductCategoryCode { get; set; }
    }
}
