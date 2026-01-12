using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractResource
    {
        public string Login { get; set; }
        public int CommContractsID { get; set; }
        public string ContractCode { get; set; }
        //public Nullable<System.DateTime> ContractDate { get; set; }
        //public Nullable<System.DateTime> ContractEffectiveDate { get; set; }
        //public Nullable<int> ContractDurationMonth { get; set; }
        public Nullable<System.DateTime> ContractExpirationDate { get; set; }
        //public int ContractStatusID { get; set; }
        public string EvasionFlowStatus { get; set; }
        //public Nullable<bool> IsToEvade { get; set; }
        //public bool IsDraft { get; set; }
        //public bool IsInvoicingDepartmentOK { get; set; }
        //public int ServiceId { get; set; }
        //public int CommContractsServicesTypesID { get; set; }
        public string Description { get; set; }
        public int CommContractsServicesItemsID { get; set; }
        public Nullable<int> ArticleID { get; set; }
        public string ResourceCode { get; set; }
        public Nullable<System.DateTime> ResourceAssignDate { get; set; }
        public int IDRisorsaEsterna { get; set; }
        public System.DateTime DataInizioValidita { get; set; }
        public Nullable<System.DateTime> DataFineValidita { get; set; }
        public int Quantita { get; set; }
    }
}
