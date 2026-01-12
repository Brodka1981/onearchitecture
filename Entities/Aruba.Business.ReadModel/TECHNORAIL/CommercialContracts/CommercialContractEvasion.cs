using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractEvasion
    {
        public int ContractId { get; set; }
        public int ContractVersionId { get; set; }
        public string Status { get; set; }
        public int CompanyId { get; set; }
        public int BrandId { get; set; }
        public int AnagraficaId { get; set; }
        public int LoginId { get; set; }
        public string Login { get; set; }
        public string Username { get; set; }
        public string ContractCode { get; set; }
        public string SAPCode { get; set; }
        public bool IsDraft { get; set; }
        public int ContractStatusId { get; set; }
        public DateTime? ContractDate { get; set; }
        public int? ContractDurationMonth { get; set; }
        public bool IsAutoRenew { get; set; }
        public bool IsEvaded { get; set; }
        public bool IsToEvade { get; set; }
        public int? RenewDurationMonth { get; set; }
        public string PaymentTerm { get; set; }
		public string OneTimePaymentTerm { get; set; }
        public bool PaymentTermIsAnticipated { get; set; }
        public bool OneTimePaymentTermIsAnticipated { get; set; }
        public string BillingType { get; set; }
        public int BillingMonthlyFrequency { get; set; }
        public string EvasionStatus { get; set; }
        public DateTime? NextRenewServiceDate { get; set; }
        public DateTime? ContractEffectiveDate { get; set; }
        public DateTime? ContractExpirationDate { get; set; }
        public int? LastEvadedConfigurationVersionID { get; set; }
        public List<CommercialContractEvasionVersion> ContractEvasionVersions { get; set; }
        public List<CommercialContractEvasionService> ContractServices { get; set; }
        public bool IsDummyContract { get; set; }
        public bool IsInvoicingDepartmentOK { get; set; }
        public bool IsCloudUser { get; set; }
        public bool IsPartialEvaded { get; set; }
        public int NumberOfVersions { get; set; }
        public string AccountingCode { get; set; }
        public string SalesOperatorAddress { get; set; }
        public string CloudLogin { get; set; }
        public bool IsFlexible { get; set; }
        public string OfferCodeCurrent { get; set; }

    }
}