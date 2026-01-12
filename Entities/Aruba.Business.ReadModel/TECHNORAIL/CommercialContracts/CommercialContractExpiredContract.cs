using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractExpiredContract
    {
        public int ContractId { get; set; }
        public string ContractCode { get; set; }
        public string CompanyName { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string Commune { get; set; }
        public string Login { get; set; }
        public string PartitaIva { get; set; }
        public DateTime? ContractExpirationDate { get; set; }
        public int? ContractContentTypeID { get; set; }
        public string CloudLogin { get; set; }
        public bool IsNegotiationInProgress { get; set; }
        public Nullable<bool> StatoContratto { get; set; }
        public string StatoContrattoDescrizione { get; set; }
    }
}
