using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.Billing.DTO
{
    public class OrderElementPrice
    {
        public string ProductCode { get; set; }
        public decimal PriceBeforeVat { get; set; }
        public decimal PriceWithVat { get; set; }
        public decimal? VatRate { get; set; }     
    }
}
