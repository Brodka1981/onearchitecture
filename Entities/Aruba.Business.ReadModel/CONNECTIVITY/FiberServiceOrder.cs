using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceOrder
    {
        public string OrderCode { get; set; }
        public OrderStatus Status { get; set; }
        public decimal TotalPriceWithVat { get; set; }
        public DateTime? InsertedOnUtc { get; set; }
        public string Description { get; set; }        
    }
}
