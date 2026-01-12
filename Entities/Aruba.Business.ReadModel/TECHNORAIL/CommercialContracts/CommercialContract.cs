using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CommercialContract
    {
        public int ContractId { get; set; }
        public int? ContractVersionId { get; set; }
        public int CompanyId { get; set; }
        public int BrandId { get; set; }
        public int LoginId { get; set; }
        public CustomerResult Customer { get; set; }
        public string ContractCode { get; set; }
        public string SAPCode { get; set; }
        public string OfferCode { get; set; }
        public string ContractEmail { get; set; }
        public bool NegotiationInProgress { get; set; }
        public bool RenewalFromCustomerArea { get; set; }
        public int ContractStatusId { get; set; }
        public bool IsDraft { get; set; }
        public bool IsDummy { get; set; }
        public bool IsEvaded { get; set; }
        public bool IsToEvade { get; set; }
        public int? ContractEvasionStatusId { get; set; }
        public string EvasionFlowStatus { get; set; }
        public DateTime? ContractDate { get; set; }
        public int? ContractDurationMonth { get; set; }
        public bool? IsAutoRenew { get; set; }
        public int? RenewDurationMonth { get; set; }
        public int? PaymentTermId { get; set; }
		public int? OneTimePaymentTermId { get; set; }
		public int? BillingTypeId { get; set; }
        public int? BillingMonthlyFrequency { get; set; }
        public List<CommercialContractNoteInfo> Notes { get; set; }
        public string BillingNote { get; set; }
        public bool HasAllVersionsOrders { get; set; }
        public bool HasCurrentVersionOrders { get; set; }
        public bool IsDeletable { get; set; }
        public bool IsHeaderModificable { get; set; }
        public bool HasPendingUpgrade { get; set; }
        public bool HasLastEvadedConfiguration { get; set; }
        public DateTime? NextRenewServiceDate { get; set; }
        public DateTime? ContractEffectiveDate { get; set; }
        public DateTime? ContractExpirationDate { get; set; }
        public int? ActiveCommContractsVersionId { get; set; }
        public int? LastCommContractsVersionId { get; set; }
        public bool IsInvoicingDepartmentOK { get; set; }
        public bool SendMailToCustomer { get; set; }
        public bool IsBillingBody { get; set; }
        public bool IsBillingLocked { get; set; }
        public bool IsEvadedConfiguration { get; set; }
        public bool IsRenewable { get; set; }
        public bool IsDeprovisioned { get; set; }
        public int MinRenewMonthPossible { get; set; }
        public bool HasPartialEvadedVersions { get; set; }
        public string AccountingCode { get; set; }
        public bool IsFullyEvaded { get; set; }
        public List<CommercialContractService> ContractServices { get; set; }
        public List<CommercialContractAttachmentInfo> Attachments { get; set; }
        public int NumberOfVersions { get; set; }
        public int? SalesOperatorAddressId { get; set; }
        public string MigratedContractCode { get; set; }
        public int? MigratedLoginId { get; set; }
        public int? MigratedCloudComputingId { get; set; }
        public DateTime? MigrationDate { get; set; }
        public bool HasPendingMigration { get; set; }
        public bool IsBillingPostponed { get; set; }
        public bool IsFlexible { get; set; }
        public string OfferCodeCurrent { get; set; }
        public string IdDocumento { get; set; }
        public string CodiceCIG{ get; set; }
        public DateTime? ForcedActivationDate { get; set; }
        public bool IsBillingManually { get; set; }
    }
}