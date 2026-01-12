using System;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractEvasionUsedResourceCode
    {
        public string ResourceCode { get; set; }
        public int ContractId { get; set; }
        public int ContractVersionId { get; set; }
        public string ContractCode { get; set; }
        public int ServiceId { get; set; }
        public string ServiceDescription { get; set; }
        public int ServiceItemId { get; set; }
        public string ServiceItemDescription { get; set; }
        public int ServiceItemArticleId { get; set; }
        public int? ServiceIdPosizioneSAP { get; set; }
        public int? ServiceItemIdPosizioneSAP { get; set; }
        public DateTime? ServiceItemActivationDate { get; set; }
        public DateTime? ServiceItemExpirationDate { get; set; }

    }
}