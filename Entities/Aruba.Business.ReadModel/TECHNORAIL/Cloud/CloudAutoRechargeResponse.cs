using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CloudAutoRechargeResponse
    {        
        public int AutoRechargeOrderID { get; set; }
        public decimal? AutoRechargeAmount { get; set; }        
        public string Message { get; set; }
    }
}
