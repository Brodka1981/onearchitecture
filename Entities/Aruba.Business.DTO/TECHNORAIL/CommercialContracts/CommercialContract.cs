using System;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class CommercialContract
    {
        public int? ContractId { get; set; }
        public int? ContractVersionId { get; set; }
        public int CompanyId { get; set; }
        public int BrandId { get; set; }
        public int LoginId { get; set; }
        public string ContractCode { get; set; }
        public string SAPCode { get; set; }
        public string OfferCode { get; set; }
        public string ContractEmail { get; set; }
        public bool NegotiationInProgress { get; set; }
        public bool RenewalFromCustomerArea { get; set; }
        public bool IsDraft { get; set; }
        public bool IsDummy { get; set; }
        public DateTime? ContractDate { get; set; }
        public int? ContractDurationMonth { get; set; }
        public bool? IsAutoRenew { get; set; }
        public int? RenewDurationMonth { get; set; }
        public int? PaymentTermId { get; set; }
		public int? OneTimePaymentTermId { get; set; }
		public int? BillingTypeId { get; set; }
        public int? BillingMonthlyFrequency { get; set; }
        public List<CommercialContractNote> Notes { get; set; }
        public string BillingNote { get; set; }
        public bool SendMailToCustomer { get; set; }
        public bool IsBillingBody { get; set; }
        public bool IsBillingLocked { get; set; }
        public string AccountingCode { get; set; }
        public int? SalesOperatorAddressId { get; set; }        
        public bool IsBillingPostponed { get; set; }
        public bool IsFlexible { get; set; }
        public string OfferCodeCurrent { get; set; }
        public List<CommercialContractService> ContractServices { get; set; }
        public string IdDocumento { get; set; }
        public string CodiceCIG { get; set; }
        public bool IsBillingManually { get; set; }
        public DateTime? ForcedActivationDate { get; set; }
        public DateTime? ContractExpirationDate { get; set; }
        public List<CommercialContractAttachmentInfo> Attachments { get; set; }
    }
}