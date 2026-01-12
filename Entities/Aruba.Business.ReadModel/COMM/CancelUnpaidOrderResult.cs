using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CancelUnpaidOrderResult
    {
        public List<CancelUnpaidOrderMessage> ResultList ;
    }

    public class CancelUnpaidOrderMessage
    {
        public string orderCode { get; set; }
        public string Error { get; set; }
        public bool Success { get; set; } 
 
    }
}
