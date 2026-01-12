using System;

namespace Aruba.Business.ReadModel
{
    public class CloudFlexibleContract
    {
        public int FlexibleContractID { get; set; }
        public int IDCloudComputing { get; set; }
        public int? InvoiceFrequency { get; set; }
        public string Note { get; set; }
        public string OperatorName { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public DateTime? DeletedOnUtc { get; set; }
        public DateTime? ModifiedOnUtc { get; set; }
        public int ContractStatusID { get; set; }
        public string ContractStatusDescription { get; set; }
        public int ContractActivationStatusID { get; set; }
        public string ContractActivationStatusDescription { get; set; }
        public string InitialParameters { get; set; }
        public int IDLogin { get; set; }
        public string Login { get; set; }
        public string CloudComputingStatusDescription { get; set; }
        public DateTime? DataAttivazione { get; set; }
        public DateTime? DataDisattivazione { get; set; }
        public bool AvvisiSMS { get; set; }
        public decimal? SogliaAvvisiSMS { get; set; }
        public int? UserID { get; set; }
        public string Descrizione_tipo_servizio { get; set; }
        public int? CompanyID { get; set; }
        public int? ParentCompanyID { get; set; }
        public string RivenditoreNome { get; set; }
        public string RivenditoreTag { get; set; }
        public int? IDTipoPagamenti { get; set; }
        public string Descrizione_Pagamento { get; set; }
        public string TestoDescrizione { get; set; }
        public string Language { get; set; }
        public int? FriendCodeID { get; set; }
        public bool? GeneratedFriendCoupon { get; set; }
        public int? ViesAttempts { get; set; }
        public DateTime? ViesFirstAttemptDate { get; set; }
        public decimal? CreditToAutoRecharge { get; set; }
        public bool? HasActivationError { get; set; }
        public string LastMessage { get; set; }
        public decimal? MonthlyCommitment { get; set; }
        public decimal? MonthlyProjection { get; set; }
        public DateTime? MonthlyProjectionUpdatedOnUtc { get; set; }
        public int? IDAnagrafica { get; set; }
        public string PartitaIva { get; set; }
        public string CommLanguage { get; set; }
        public string Username { get; set; }
        public string ContractCode { get; set; }
        public string OfferCode { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public bool CommitmentAdjustmentOrderEnabled { get; set; }
        public bool HideContractInCustomerArea { get; set; }
    }
}
