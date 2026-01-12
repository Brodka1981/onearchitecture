using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class SmsOrderToProvision
    {
        public int IDOrdine { get; set; }
        public string UsernameMobyt { get; set; }
        public int IDAnagrafica { get; set; }
        public string Login { get; set; }
        public Nullable<decimal> IDArticolo { get; set; }
        public int IDItems { get; set; }
    }
}
