using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.Billing.Enums;

namespace Aruba.Business.Billing.DTO
{
    public class Order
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
        //public int OrderID { get; set; }
        public OrderStatus Status { get; set; }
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

        public int? OrderPaymentStatusID { get; set; }
        public decimal? ResidualAmount { get; set; }
       

        public List<OrderElement> OrderElements { get; set; }
        public List<int> ContractsIds { get; set; }
        public string CompanyPaymentConditionCode { get; set; }

        public BillingCustomerData BillingInfo { get; set; }

    }
}
