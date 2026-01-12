using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.ImportPaymentProvider
{
    public class DecodedPaymentFile
    {
        public bool Success { get; set; }
        //public MessageCode Error { get; set; }
        public List<PaymentInfo> PaymentInfo { get; set; }
        public List<PaymentStatistics> PaymentStatistics { get; set; }
    }
}
