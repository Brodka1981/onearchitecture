
using Aruba.Business.DTO.Enums;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class SetInvoicingDataRequest
    {
        public int IDCompany { get; set; }
        public string Login { get; set; }
        public string InvoicePec { get; set; }
        public string SdiCode { get; set; }
        public List<InvoiceDataService> Services { get; set; }
        public List<int> Orders { get; set; }
        public string Operator { get; set; }
        public string ClientIP { get; set; }
        public string AppName { get; set; }
        public InvoiceCustomerType? CustomerType { get; set; }
        public bool IsAutoRenew { get; set; }
        public CustomerInvoiceIdentity CustomerInvoiceIdentity { get; set; }
        public ThirdPartyInvoiceData ThirdPartyInvoiceData { get; set; }
        public InvoiceData InvoiceData { get; set; }
        /// <summary>
        /// If true force return operation
        /// </summary>
        public bool? BypassOperation { get; set; }
    }
}
