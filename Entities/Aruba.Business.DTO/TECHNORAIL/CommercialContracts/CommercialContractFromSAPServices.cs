using System;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class CommercialContractFromSAPServices: CommercialContractService
    {
        public DateTime? dataInizioValidita { get; set; }//aggiunta
        public DateTime? dataFineValidita { get; set; }//aggiunta
        public List<CommercialContractFromSAPServiceItem> ItemsDettaglio { get; set; }
    }

    public class CommercialContractFromSAPServiceItem : CommercialContractServiceItem
    {
        public DateTime? dataInizioValidita { get; set; }//aggiunta
        public DateTime? dataFineValidita { get; set; }//aggiunta
    }
}
