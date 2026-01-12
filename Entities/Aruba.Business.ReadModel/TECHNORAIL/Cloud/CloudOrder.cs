using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    /// <summary>
    /// Map the OrdiniCloud table 
    /// </summary>
    public class CloudOrder
    {
        public int CloudOrderID { get; set; }
        public int OrderID { get; set; }
        public bool IsFirstOrder { get; set; }
        public int? CouponID { get; set; }
        public string CouponCode { get; set; }
        public decimal Amount { get; set; }
        public DateTime OrderDate { get; set; }
    }
}
