using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Business.DTO
{
    public class CreditRecharge
    {
        public string CompanyCode { get; set; }

        public string UserName { get; set; }

        public decimal? Unbound_Amount { get; set; }

        public decimal Bound_OrderAmount { get; set; }

        public string Bound_OrderCode { get; set; }
    }
}
