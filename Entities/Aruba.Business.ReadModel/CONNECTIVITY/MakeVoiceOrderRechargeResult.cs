using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class MakeVoiceOrderRechargeResult
    {
        public int LoginId { get; set; }
        public int OrderId { get; set; }
        public bool OrderJustPaid { get; set; }
    }
}
