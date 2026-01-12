using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceVoiceRechargeResponse
    {
        public int OrderId { get; set; }
        public bool Success { get; set; }
    }
}
