using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CommercialContractDeleteSubentriPosizioniSAP
    {
        public int? IDContratto { get; set; }
        public int? IDVersione { get; set; }
        public bool? IsChild { get; set; }
        public int? CorrelationID { get; set; }
    }
}
