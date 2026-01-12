using System;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class CommercialContractEvasion
    {
        public int ContractId { get; set; }
        public int VersionId { get; set; }
        public DateTime EvasionDate { get; set; }
        public CommercialContractEvasionResourceAssignmentDatesKind ResourceAssignmentDatesKind { get; set; }
        public List<ServiceItemToEvade> ServiceItemsToEvade { get; set; }
        public ServiceItemSubstitutions ServiceItemSubstitutions { get; set; }
        public bool? SendMail { get; set; }
        public List<ServizioContrattoDettaglio> ServiceToDowngrade { get; set; }
     
    }
}