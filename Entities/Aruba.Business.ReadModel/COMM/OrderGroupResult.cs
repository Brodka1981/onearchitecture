using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class OrderGroupResult
    {
        public OrderInfoResult OrderInfoResult { get; set; }

        public MultiOrderInfoResult MultiOrderInfoResult { get; set; }
    }
}
