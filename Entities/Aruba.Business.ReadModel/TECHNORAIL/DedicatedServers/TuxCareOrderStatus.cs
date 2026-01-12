using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class TuxCareOrderStatus
    {
        public int IdOrdine { get; set; } = 0;
        public int pagato { get; set; } = 0;
        public bool evaso { get; set; } = false;
    }
}
