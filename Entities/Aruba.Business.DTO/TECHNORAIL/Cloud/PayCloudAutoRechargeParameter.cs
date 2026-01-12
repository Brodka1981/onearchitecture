using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class PayCloudAutoRechargeParameter
    {
        public int CloudComputingId { get; set; }
        public int OrderId { get; set; }        
        public int CustomerId { get; set; }
        public decimal TotalAmount { get; set; }
        public string Login { get; set; }
    }
}
