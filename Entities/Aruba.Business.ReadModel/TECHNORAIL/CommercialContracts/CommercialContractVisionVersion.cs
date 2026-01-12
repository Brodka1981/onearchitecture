using System;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractVisionVersion
    {
        public int? ContractVersionId { get; set; }
        public string Status { get; set; }
        public bool IsDraft { get; set; }
        public bool IsInvoicingDepartmentOK { get; set; }
        public string EvasionStatus { get; set; }
        public DateTime? ContractDate { get; set; }
        public int? ContractDurationMonth { get; set; }
        public DateTime? ContractEffectiveDate { get; set; }
        public DateTime? ContractExpirationDate { get; set; }
        public DateTime? NextRenewServiceDate { get; set; }
        public bool IsAutoRenew { get; set; }
        public int? RenewDurationMonth { get; set; }
        public string PaymentTerm { get; set; }
        public string OneTimePaymentTerm { get; set; }
        public string BillingType { get; set; }
        public decimal TotalDiscountValue { get; set; }
        public decimal TotalCalculatedValue { get; set; }
        public decimal TotalRecurringAmountWithoutVatValue { get; set; }
        public decimal TotalOneTimeAmountWithoutVatValue { get; set; }
        public decimal TotalRecurringAmountWithVatValue { get; set; }
        public decimal TotalOneTimeAmountWithVatValue { get; set; }
        public bool IsPartialEvaded { get; set; }
        public bool IsBillingLocked { get; set; }
        public string AccountingCode { get; set; }
        public int CustomerId { get; set; }
        public bool IsBillingPostponed { get; set; }
        public bool IsFlexible { get; set; }
        public string OfferCodeCurrent { get; set; }
    }
}