using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CommercialContractMultiOrderPayment
    {
        public bool PaymentIsAnticipated { get; set; }
        public string MultiOrderId { get; set; }
        public List<int> OrderIds { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
