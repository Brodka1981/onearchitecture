using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractSAPStatiRichieste
    {
        public int IDStatoRichiesta { get; set; }
        public string StatoRichiesta { get; set; }
        public bool IsOpen { get; set; }
        public bool IsClosed { get; set; }
        public bool IsFailed { get; set; }
    }
}
