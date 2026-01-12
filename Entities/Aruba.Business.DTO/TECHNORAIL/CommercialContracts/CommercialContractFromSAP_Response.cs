using System;
using System.Collections.Generic;


namespace Aruba.Business.DTO
{
    public class CommercialContractFromSAP_Response
    {
        public string id { get; set; } //modificato idContratto
        public string xCorrelationId { get; set; }
        public DateTime? validFrom { get; set; }//aggiunto, ? può essere null
        public DateTime? validTo { get; set; }//aggiunto
        public string login { get; set; }//spostato
        public string registryId { get; set; }//spostato, IdAnagrafica
        public string aru { get; set; }//nuovo
        public string contractCode { get; set; }//spostato, CodiceContratto
        public string contractVersion { get; set; }//spostato
        public bool success { get; set; }//spostato
        public List<SAPPositionDetails> positions { get; set; }
        public List<ValidationResult> errors { get; set; }
    }
    public class SAPPositionDetails // stessa struttura per i service che per gli item
    {
        public string sapPosition { get; set; } //
        public int? packageId { get; set; } //
        public int? orderArticleId { get; set; } //
        public int? itemArticleId { get; set; } //
        public int? osaId { get; set; }
        public string sapMaterialNo { get; set; } 
        public string admin { get; set; } //ServerDedicati.NomeServer
        public List<SAPMaterialConfigurationDetails> configuration { get; set; }
    }
    public class SAPMaterialConfigurationDetails
    {
        public string characteristic { get; set; }
        public string value { get; set; }
    }
    public class ValidationResult
    {
        public string code { get; set; }
        public string description { get; set; }
    }
}
