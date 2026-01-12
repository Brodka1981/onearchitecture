using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractInvoicing
    {
        public int ContractId { get; set; }
        public int ContractVersionId { get; set; }
        public int CompanyId { get; set; }
        public int BrandId { get; set; }
        public int CustomerId { get; set; }
        public int LoginId { get; set; }
        public string Login { get; set; }
        public string Username { get; set; }
        public string ContractCode { get; set; }
        public int ContractStatusId { get; set; }
        public DateTime ContractDate { get; set; }
        public int ContractDurationMonth { get; set; }
        public bool IsAutoRenew { get; set; }
        public int? RenewDurationMonth { get; set; }
        public string PaymentTerm { get; set; }
        public string OneTimePaymentTerm { get; set; }
        public string BillingType { get; set; }
        public bool IsInvoicingDepartmentOK { get; set; }
        public bool HasAllVersionsOrders { get; set; }
        public bool HasPendingUpgrade { get; set; }
        public DateTime? ContractEffectiveDate { get; set; }
        public DateTime? ContractExpirationDate { get; set; }
        public List<CommercialContractInvoicingVersion> ContractInvoicingVersions { get; set; }
        public List<CommercialContractService> ContractServices { get; set; }
        public List<CommercialContractAttachmentInfo> ContractAttachments { get; set; }
        public bool IsDummyContract { get; set; }
        public string EvasionStatus { get; set; }
        public bool IsDraft { get; set; }
        public DateTime? NextRenewServiceDate { get; set; }
        public bool IsBillingLocked { get; set; }
        public string AccountingCode { get; set; }
        public string SalesOperatorAddress { get; set; }
        public List<CommercialContractNoteInfo> Notes { get; set; }
        public string BillingNote { get; set; }
        public bool IsBillingPostponed { get; set; }
        public bool IsFlexible { get; set; }
    }
}