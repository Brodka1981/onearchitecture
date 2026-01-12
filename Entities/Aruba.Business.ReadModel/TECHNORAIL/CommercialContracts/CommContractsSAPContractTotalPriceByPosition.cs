using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CommContractsSAPContractTotalPriceByPosition
    {
        public int CommContractsID { get; set; }
        public int CommContractsVersionID { get; set; }
        public int? ServiceIdPosizioneSAP { get; set; }
        public int? ItemIdPosizioneSAP { get; set; }
        public decimal TotalPriceMonthly { get; set; }
        public decimal TotalPriceOneTime { get; set; }
    }
}
