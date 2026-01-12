using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class OrderElementPrice
    {        
        public int? PricingTypeID { get; set; }
        public decimal PriceBeforeVat { get; set; }
        public decimal PriceWithVat { get; set; }
        public decimal? VatRate { get; set; }        
    }
}
