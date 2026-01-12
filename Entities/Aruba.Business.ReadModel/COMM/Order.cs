using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class Order : OrderInfo
    {
        public List<OrderElement> OrderElements { get; set; }
        public List<int> ContractsIds { get; set; }
    }
}
