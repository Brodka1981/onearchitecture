using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
   public class CommercialContractFromSAP
    {
        public string xCorrelationId { get; set; }
        public int? idRichiesta { get; set; }

        //TODO:DA SPOSTARE CALLBACK A SAP
        /*public int? idContratto { get; set; }
        public string codiceContratto { get; set; }
        public int? idLogin { get; set; }
        public int? idAnagrafica { get; set; }*/

        public List<CommercialContractSAPValidationResult>  validationResult { get; set; }

}

    public class CommercialContractSAPValidationResult
    {
        public string errorCode { get; set; }
        public string errorMessage { get; set; }
    }
}
