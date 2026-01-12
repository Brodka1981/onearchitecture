using System;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractCloudInfo
    {
        public int CommContractsID { get; set; }
        public string ContractCode { get; set; }
        public string OfferCode { get; set; }
        public string ContractEmail { get; set; }
        public bool NegotiationInProgress { get; set; }
        public bool RenewalFromCustomerArea { get; set; }
        public int CustomerID { get; set; }
        public DateTime? ContractDate { get; set; }
        public DateTime? ContractEffectiveDate { get; set; }
        public DateTime? ContractExpirationDate { get; set; }
        public DateTime? NextRenewServiceDate { get; set; }
        public int? ContractDurationMonth { get; set; }
        public int? RenewDurationMonth { get; set; }
        public string CompanyName { get; set; }
        public string PartitaIva { get; set; }
        public string Email { get; set; }
        public string Login { get; set; }
        public int LoginId { get; set; }
        public string Address { get; set; }
        public string Commune { get; set; }
        public bool IsDraft { get; set; }
        public int? ContractStatusId { get; set; }
        public int? ContractEvasionStatusId { get; set; }
        public bool HasPartialEvadedVersions { get; set; }
        public string EvasionFlowStatus { get; set; }
        public decimal? ServicesPrice { get; set; }
        public bool IsToEvade { get; set; }
        public bool IsInvoicingDepartmentOK { get; set; }
        public bool SendMailToCustomer { get; set; }
        public bool IsDummyContract { get; set; }
        public bool IsExpired { get; set; }
        public int? ContractContentTypeID { get; set; }
        public string CloudLogin { get; set; }
        public bool IsFlexible { get; set; }
        public bool IsBillingManually { get; set; }

    }
}