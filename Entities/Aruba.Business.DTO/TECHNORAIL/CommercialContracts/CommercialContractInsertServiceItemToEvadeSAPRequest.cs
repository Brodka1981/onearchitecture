using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CommercialContractInsertServiceItemToEvadeSAPRequest
    {
        public int modalita { get; set; }
        public int ContractId { get; set; }
        public int? ContractVersionId { get; set; }
        public string ContractCode { get; set; }
        public List<ServizioContrattoDettaglio> serviziContratto { get; set; }

    }
}
