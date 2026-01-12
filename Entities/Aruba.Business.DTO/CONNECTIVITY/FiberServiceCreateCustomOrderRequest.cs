using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class FiberServiceCreateCustomOrderRequest
    {
        public int ServiceId { get; set; }
        public bool AutoPay { get; set; }
        public string OperatorName { get; set; }
        public FiberServiceCreateCustomOrderProduct[] Products { get; set; }
    }

    public class FiberServiceCreateCustomOrderProduct
    {
        public string ProductCode { get; set; }
        public decimal Price { get; set; }
    }
}
