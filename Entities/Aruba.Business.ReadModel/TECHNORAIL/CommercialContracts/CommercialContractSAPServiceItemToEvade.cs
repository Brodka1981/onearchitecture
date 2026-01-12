using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractSAPServiceItemToEvade
    {
        public int IDContratto { get; set; }
        public int IDVersione { get; set; }
        public int CommContractsServicesID { get; set; }
        public int CommContractsServicesItemsID { get; set; }
        public int OriginalServiceItemID { get; set; }
        public int? IdPosizioneSAP { get; set; }
        public int? IdPosizioneSAPRif { get; set; }
        public DateTime? EvasionDate { get; set; }
        public bool IsEvaded { get; set; }
    }
}
