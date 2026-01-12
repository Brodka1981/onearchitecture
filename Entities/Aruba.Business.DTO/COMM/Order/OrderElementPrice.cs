using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class OrderElementPrice
    {
        public int PriceListElementID { get; set; }
        public int? PriceModifierRuleID { get; set; }
        public int? VatRateID { get; set; }
        public decimal PriceBeforeVAT { get; set; }
        public decimal PriceWithVAT { get; set; }
    }
}
