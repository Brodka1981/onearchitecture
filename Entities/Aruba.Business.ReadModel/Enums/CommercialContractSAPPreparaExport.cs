using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.Enums
{
    public enum CommercialContractSAPPreparaExportAzioni
    {
        NonDefinita = -1,
        Prepara = 0,
        Normalizza = 1,
    }
    /* usate per la preparazione dei contratti da esportare verso SAP */
    public class CommercialContractSAPOperazioniPreparazione
    { 
        public enum SequenzaPreparazione
        {
            CommContractsSAPPropagateIdPosizioneSAP = 0,
            WFUpdateCommercialContractSAP = 1,
            WFCommercialContractInvoicingSAP = 2,
            CommContractsSAPSetServerExpirationDate=3
        }
        public enum SequenzaNormalizzazione
        {
            CommContractsSAPPropagateIdPosizioneSAP = 0,
            WFUpdateCommercialContractSAP = 1,
            WFCommercialContractInvoicingSAP = 2,
            WFContractEvasion = 3,
            CommContractsSAPSetServerExpirationDate = 4
        }
    }
}

