using Aruba.Business.ReadModel.DELIVERY.ESecurity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
   public class GetSpidStatusByOrderIdResult: ServiceStatusResult
    {
        public int ItemId { get; set; }
        public int? ArticleIdOrder { get; set; }
        public int? ArticleIdItem { get; set; }
        public string ArticleDescription { get; set; }
        public bool FlagEvaso { get; set; }
        public string StatusCode { get; set; }
        public string ProductCode { get; set; }
        public bool IsProvisioned { get; set; }
    }
    
}
