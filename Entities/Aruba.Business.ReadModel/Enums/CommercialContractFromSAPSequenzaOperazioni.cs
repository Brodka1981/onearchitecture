using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.Enums
{
    public class CommercialContractFromSAPSequenzaOperazioni
    {
        public enum SequenzaInserimento 
        {
            CommercialContractSAPValidator=0,
            WFInsertCommercialContract=1,
            WFUpdateCommercialContractSAP=2,
            WFCommercialContractInvoicingSAP=3,
            WFCommercialContractInsertServiceItemToEvadeSAP=4
        }
        public enum SequenzaModifica {
            CommercialContractSAPValidator=0,
            WFUpdateCommercialContractSAP=1,
            WFCommercialContractInvoicingSAP=2,
            WFCommercialContractInsertServiceItemToEvadeSAP=3,
            WFContractEvasion=4,
            WFCommercialContractDeleteServiceItemToEvadeSAP=5,
            WFCommContractsSAPFixContractDate=6
        }
        public enum SequenzaDisdetta {
            CommercialContractSAPValidator=0,
            WFUpdateCommercialContractStatus=1
        }
        public enum SequenzaEstensione {
            CommercialContractSAPValidator=0,
            WFSaveOrderCommercialContract=1 
            //WFContractRenew = 1
        }
       
        public enum SequenzaSubentro
        {
            CommercialContractSAPValidator=0,
            WFInsertContractMigrationSAP=1,
            WFMigrateContract=2,
            WFCommercialContractDeleteSubentriPosizioniSAP=3
        }
        public enum SequenzaEvasione
        {
            CommercialContractSAPValidator = 0,
            WFContractEvasion=1,
            WFCommercialContractDeleteServiceItemToEvadeSAP=2,
            WFCommContractsSAPFixContractDate=3
        }
  
    }
}
