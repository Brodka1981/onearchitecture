using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class EncodedDedicatedServerOrder
    {
        public int CustomerID { get; set; }
        public int Duration { get; set; }
        public int? PaymentID { get; set; }
        public string jsonSerialized { get; set; }
    }
}
