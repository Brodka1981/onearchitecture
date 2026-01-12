using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class UpdateOrderPaymentStatus
    {
        public string OrderCode { get; set; }
        public string OrderPaymentStatus { get; set; }

    }
}
