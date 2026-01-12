using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class OrderInfo
    {
        public string CompanyCode { get; set; }
        public string BrandCode { get; set; }
        public string BrandName { get; set; }
        public string CustomerCode { get; set; }
        public string Username { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string BusinessName { get; set; }
        public string Description { get; set; }
        public string MainCategoryCode { get; set; }
        public string Profile { get; set; }

        //public int OrderID { get; set; }
        public OrderStatus Status {get; set;}
        public OrderBillingStatus BillingStatus { get; set; }
        public decimal TotalPriceBeforeVat { get; set; }
        public decimal TotalPriceWithVat { get; set; }
        public decimal? PaymentPrice { get; set; }
        public DateTime? InsertedOnUtc { get; set; }
        public DateTime? PaidOnUtc { get; set; }
        public DateTime? ProcessedOnUtc { get; set; }
        public int ContractsCount { get; set; }
        public string CurrencyCode { get; set; }
        public string OrderCode { get; set; }
        public string CompanyPaymentConditionCode { get; set; }
        public int? OrderPaymentStatusID { get; set; }
        public decimal? ResidualAmount { get; set; }
        public int? ServiceType { get; set; }
        public string MultiOrderID { get; set; }
        public MultiOrderServiceStatus ServiceStatus { get; set; }
        public bool IsPartOfMultiOrder { get; set; }
        public List<OrderArticle> Articles { get; set; }
        public string OrderDescription { get; set; }
        public bool CloudPaidWithVoucher { get; set; }
        public decimal VoucherAmount { get; set; }
        public decimal DiscountAmount { get; set; }
		public int? ServiceId { get; set; }
		public bool IsAutoRenewEnabled { get; set; }
        public bool IsAutoRecharged { get; set; }
        public bool IsPaymentDisabled { get; set; }
        public int? AssociatedServiceStatus { get; set; }
		public bool? IsFirstOrder { get; set; }
	}
}
