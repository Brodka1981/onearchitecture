using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class OrderToNotify
    {
        public int CustomerID { get; set; }
        public int OrderID { get; set; }
        public decimal OrderAmount { get; set; }
        public int CompanyID { get; set; }
        public int BrandID { get; set; }
    }
}
