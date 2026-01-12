using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractOrderResourcesDetail
    {
        public int CommContractsID { get; set; }
        public int CommContractsVersionID { get; set; }
        public int CommContractsServicesID { get; set; }
        public int CommContractsServicesTypesID { get; set; }
        public int ServiceArticleID { get; set; }
        public int CommContractsServicesItemsID { get; set; }
        public string ResourceCode { get; set; }
        public string MultiOrdersID { get; set; }
        public int OrderID { get; set; }
        public int IDRisorsaEsterna { get; set; }
        public string CodiceRisorsa { get; set; }
        public int IDArticolo { get; set; }
        public DateTime DataInizioValidita { get; set; }
        public DateTime? DataFineValidita { get; set; }
        public DateTime DataInserimento { get; set; }
        public int Quantita { get; set; }
        public string Tag { get; set; }
        public int LoginID { get; set; }
        public int? ServiceIdPosizioneSAP { get; set; }
        public int? ServiceItemIdPosizioneSAP { get; set; }
        public DateTime? ServiceItemActivationDate { get; set; }
        public DateTime? ServiceItemExpirationDate { get; set; }

    }
}