using System;
using System.Collections.Generic;
using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractDetail
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int CompanyId { get; set; }
        public string ContractCode { get; set; }
        public int LastCommContractsVersionID { get; set; }
        public int? PrevCommContractsVersionID { get; set; }
        public int? StatusID { get; set; }
        public CommContractsEvasionStatus? EvasionStatus { get; set; }
        public bool? IsToEvade { get; set; }
        public bool? IsEvaded { get; set; }
        public bool? IsToPay { get; set; }
        public DateTime? NextRenewServiceDate { get; set; }
        public int LoginID { get; set; }
        public string Login { get; set; }
        public int VersionID { get; set; }
        public bool IsInvoicingDepartmentOK { get; set; }
        public bool IsEvadedConfiguration { get; set; }
        public DateTime? ContractDate { get; set; }
        public int? DurationMonth { get; set; }
        public bool? IsAutoRenew { get; set; }
        public bool IsDraft { get; set; }
        public int? ServiceRenewMonthlyFrequency { get; set; }
        public bool? HasPendingUpgrade { get; set; }
        public int? MultiordersCreated { get; set; }
        public string FirstMultiorderCreated { get; set; }
        public List<CommercialContractServiceDetail> Services { get; set; }
        public int? PaymentTermId { get; set; }
        public bool? PaymentTermIsAnticipated { get; set; }
        public int? PaymentTypeId { get; set; }
		public int? OneTimePaymentTermId { get; set; }
		public bool? OneTimePaymentTermIsAnticipated { get; set; }
		public int? OneTimePaymentTypeId { get; set; }
		public bool SendMailToCustomer { get; set; }
        public bool IsDummyContract { get; set; }
        public int? BillingTypeId { get; set; }
        public int? RenewDurationMonth { get; set; }
        public DateTime? ContractInputDate { get; set; }
        public bool IsBillingLocked { get; set; }
        public bool IsBillingPostponed { get; set; }
        public bool IsFlexible { get; set; }
        public DateTime? ForcedActivationDate { get; set; }
    }

    public class CommercialContractServiceDetail
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public decimal? PriceMonthly { get; set; }
        public decimal? PriceOneTime { get; set; }
        public int? Quantity { get; set; }
        public bool? HasPricesInItemsDetail { get; set; }
        public int ServiceArticleID { get; set; }
        public string ServiceArticleDes { get; set; }
        public string ServiceArticleCode { get; set; }
        public int? ServicesStatusID { get; set; }
        public Enums.CommContractsServiceType ServiceType { get; set; }
        public string ServiceTypeDes { get; set; }
        public int? PrevCommContractsServicesID { get; set; }
        public List<CommercialContractServiceItemDetail> ServiceItems { get; set; }
        public List<CommercialContractServiceOrder> Orders { get; set; }
        public List<CommercialContractServicesAssigned> ServicesAssigned { get; set; }
        public int EvadedQuantity { get; set; }
        public bool IsCustom { get; set; }
        public int? IdPosizioneSAP { get; set; }
    }

    public class CommercialContractServicesAssigned
    {
        public int ServiceID { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public int? StatusID { get; set; }
    }

    public class CommercialContractServiceItemDetail
    {
        public int Id { get; set; }
        public int? ArticleID { get; set; }
        public bool IsDiscountArticle { get; set; }
        public int? CategoryId { get; set; }
        public int? SubcategoryId { get; set; }
        public string ArticleDes { get; set; }
        public string ArticleCode { get; set; }
        public string Description { get; set; }
        public bool IsBaseConfig { get; set; }
        public bool IsBundle { get; set; }
        public bool IsMasterServiceArticle { get; set; }
        public string ProductCode { get; set; }
        public int Quantity { get; set; }
        public decimal? PriceOneTime { get; set; }
        public decimal? PriceMonthly { get; set; }
        public int? PrevCommContractsServicesItemsID { get; set; }
        public int? IdPosizioneSAP { get; set; }
        public int? IdPosizioneSAPRif { get; set; }
        public DateTime? ActivationDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public int EvadedQuantity { get; set; }
        public decimal EvadedPrice
        {
            get
            {
                return Math.Round(((PriceMonthly ?? 0) / Quantity) * EvadedQuantity,4);
            }
        }
    }

    public class CommercialContractServiceOrder
    {
        public int Id { get; set; }
        public bool Cancelled { get; set; }
    }
}
