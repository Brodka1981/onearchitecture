using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractServicesItemsByResourcesResult
    {
        public string ContractCode { get; set; }
        public string ServiceDescription { get; set; }
        public string ItemDescription { get; set; }
        public string ResourceCode { get; set; }
        public int? ServiceIdPosizioneSAP { get; set; }
        public int? ItemIdPosizioneSAP { get; set; }
        public DateTime? ItemActivationDate { get; set; }
        public DateTime? ItemExpirationDate { get; set; }

    }
}