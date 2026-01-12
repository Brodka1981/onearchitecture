using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CommercialContractFromSAP
    {
        public string id { get; set; }
        public string xCorrelationId { get; set; }
        public string changeType { get; set; }
        public DateTime? updatedOn { get; set; }
        public DateTime sentOn { get; set; }
        public bool forceNewVersion { get; set; }
        public string contractCode { get; set; }
        public string contractVersion { get; set; }
        public DateTime placedOn { get; set; }
        public DateTime? startsOn { get; set; }
        public DateTime? expiresOn { get; set; }
        public int monthsContractDuration { get; set; }
        public bool automaticRenewal { get; set; }
        public int monthsRenewalDuration { get; set; }
        public string paymentTerms { get; set; }
        public string oneTimePaymentTerms { get; set; }
        public string period { get; set; }
        public string currencyCode { get; set; }
        public string sapBpCode { get; set; }
        public string sapCaCode { get; set; }
        public string legacyRegistryId { get; set; }
        public string legacyLogin { get; set; }
        public string aru { get; set; }
        public List<PositionDetails> positions { get; set; }
        public List<SAPTextDetails> texts { get; set; }
        public List<SAPNoteDetails> notes { get; set; }
        public List<SAPDocumentDetails> documents { get; set; }

    }
    public class PositionDetails
    {
        public int? packageId { get; set; }
        public int? orderArticleId { get; set; }
        public int? itemArticleId { get; set; }
        public int? osaId { get; set; }
        public string sapPosition { get; set; }
        public string sapMaterialNo { get; set; }
        public string operationType { get; set; }
        public string materialType { get; set; }
        public string contractReference { get; set; }
        public string contractReferencePosition { get; set; }
        public string positionReference { get; set; }
        public string description { get; set; }
        public List<SAPMaterialConfiguration> configuration { get; set; }
        public string salesType { get; set; }
        public bool recurring { get; set; }
        public DateTime? startsOn { get; set; }
        public DateTime? endsOn { get; set; }
        public decimal qty { get; set; }
        public string unitOfMeasure { get; set; }
        public decimal? unaTantumUnitPrice { get; set; }
        public decimal? recurringUnitPrice { get; set; }
        public decimal? monthlyPrice { get; set; }
        public bool priceDetail { get; set; }
        public int qtyPriceRef { get; set; }
        public string serviceType { get; set; }
        public List<SAPItemDetails> items { get; set; }
      
    }
    public class SAPMaterialConfiguration
    {
        public string characteristic { get; set; }
        public string value { get; set; }
    }
    public class SAPItemDetails
    {
        public int? packageId { get; set; }
        public int? orderArticleId { get; set; }
        public int? itemArticleId { get; set; }
        public int? osaId { get; set; }
        public string sapPosition { get; set; }
        public string sapMaterialNo { get; set; }
        public string operationType { get; set; }
        public string materialType { get; set; }
        public string contractReference { get; set; }
        public string contractReferencePosition { get; set; }
        public string parentPosition { get; set; }
        public string positionReference { get; set; }
        public string description { get; set; }
        public List<SAPMaterialConfiguration> configuration { get; set; }
        public string salesType { get; set; }
        public bool recurring { get; set; }
        public DateTime? startsOn { get; set; }
        public DateTime? endsOn { get; set; }
        public decimal qty { get; set; }
        public string unitOfMeasure { get; set; }
        public decimal? unaTantumUnitPrice { get; set; }
        public decimal? recurringUnitPrice { get; set; }
        public decimal? monthlyPrice { get; set; }
        public bool priceDetail { get; set; }
        public int qtyPriceRef { get; set; }
        public string serviceType { get; set; }
    }
    public class SAPTextDetails {
        public string id { get; set; }
        public string position { get; set; }
        public string textProgressive { get; set; }
        public string text { get; set; }
    }
    public class SAPNoteDetails
    {
        public string progressive { get; set; }
        public string user { get; set; }
        public string timestamp { get; set; }
        public string textProgressive { get; set; }
        public string text { get; set; }
    }
    public class SAPDocumentDetails
    {
        public string id { get; set; }
        public string fileName { get; set; }
        public string internalFileName { get; set; }
        public DateTime? uploadedOn { get; set; }
    }
}
