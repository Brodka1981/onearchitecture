using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class PaymentOrder
    {
        public string OrderCode { get; set; }
        public decimal Amount { get; set; }
        public decimal ActiveRebate { get; set; }
        public decimal PassiveRebate { get; set; }
    }
}
