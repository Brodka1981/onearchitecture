using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class OrderPaymentRemind
    {
        public int OrderID { get; set; }
        public System.DateTime CreatedOnUtc { get; set; }
        public string ProductCategoryCode { get; set; }
        public string Description { get; set; }
        public decimal TotalPriceWithVat { get; set; }
        public string CustomerEmail { get; set; }
        //public int CustomerID { get; set; }
        public string CustomerCode { get; set; }
    }
}
