using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class DiscountItem
    {
        public string AppliedDiscountCode { get; set; }        
        public string AppliedOnProductCode { get; set; }        
        public decimal DiscountedPrice { get; set; }                
        public string ProductCodeDiscount { get; set; }
        public int? AppliedOnDuration { get; set; }
        public int? AppliedOnQuantity { get; set; }
        public int? AddDuration { get; set; }
        public int? OrderIndex { get; set; }        
    }
}
