using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class OrderBilled
    {
        public int OrderId { get; set; }
        public int PaymentId { get; set; }
    }
}
