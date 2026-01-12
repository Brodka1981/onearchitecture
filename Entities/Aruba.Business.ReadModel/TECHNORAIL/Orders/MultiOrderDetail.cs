using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class MultiOrderDetail
    {
        public string MultiOrderId { get; set; }
        public List<OrderDetail> Orders { get; set; }
    }

    
}
