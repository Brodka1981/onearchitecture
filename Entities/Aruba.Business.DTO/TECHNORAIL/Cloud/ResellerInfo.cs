using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class ResellerInfo
    {
        public string ResellerName { get; set; }
        public string ResellerTag { get; set; }
        public int? PaymentTypeIdFido { get; set; }
        public int? Discount { get; set; }
    }
}
