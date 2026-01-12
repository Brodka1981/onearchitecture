using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class DiscountOrder
    {                
        public string ProductCodeDiscount { get; set; }        
        public int? AddDuration { get; set; }
        public decimal? DiscountRate { get; set; }
    }
}
