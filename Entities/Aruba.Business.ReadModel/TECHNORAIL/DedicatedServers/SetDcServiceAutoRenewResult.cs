using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class SetDcServiceAutoRenewResult
    {
        public bool Success { get; set; }        
        public string UserName { get; set; }        
        public int CustomerID { get; set; }        
        public int ServiceID { get; set; }
        public string ServiceName { get; set; }
        public bool SendMail { get; set; }
    }
}
