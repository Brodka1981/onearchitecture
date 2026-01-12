using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractOceanoUnaccountedData
    {
        public string ContractCode { get; set; }
        public int CustomerId { get; set; }
        public string Login { get; set; }
        public bool IsBillingBody { get; set; }
        public string BillingNote { get; set; }
        public int ServiceTypeId { get; set; }
        public int ServiceId { get; set; }
        public string ServiceDescription { get; set; }
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public List<CommercialContractOceanoUnaccountedItem> Items { get; set; }
        public int PaymentId { get; set; }
        public int PaymentTypeId { get; set; }
        public DateTime PaymentDate { get; set; }
        public string VatCode { get; set; }
        public string CurrencyCode { get; set; }
        public string AccountingCode { get; set; }
    }
}
