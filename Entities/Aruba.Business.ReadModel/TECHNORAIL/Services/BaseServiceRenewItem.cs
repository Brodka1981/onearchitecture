using System;

namespace Aruba.Business.ReadModel.TECHNORAIL.Services
{
    public abstract class BaseServiceRenewItem
    {
        public int IDAnagrafica { get; set; }
        public int IDOrdine { get; set; }
        public int IDCollegamento { get; set; }
        public int Duration { get; set; }
        public int Quantity { get; set; }
        public int CompanyId { get; set; }
        public decimal TotalGrossAmount { get; set; }
        public decimal? TotalNetAmount { get; set; } //added in order to manage total without VAT when paying orders with Wallet payment type
        public int DeviceType { get; set; }
        public int DeviceID { get; set; }
        public string Login { get; set; }
        public int UserId { get; set; }
        public int IDService { get; set; }
        public string ProductCode { get; set; }
        public int ProductType { get; set; }
        public int ServiceType { get; set; } //added to manage config parameters retrieval in order to setting CBA Pay methods api requests parameters: ProductName & DataCenter, when orders with Wallet payment type. This property was already used for other purposes by mean a derived class from SMS Team in their workflows/api logic.
        public CustomerInfo CustomerInfo { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public DateTime? RetryUntilDate { get; set; }
        public int? DaysToServiceExpiration { get; set; }
        public int? DaysOfSeniority { get; set; }
        public string[] CustomInfo { get; set; }
        public int? IDSubaccount { get; set; }
    }
}