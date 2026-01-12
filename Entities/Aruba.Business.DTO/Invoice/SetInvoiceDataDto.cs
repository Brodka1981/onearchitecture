using Aruba.Business.DTO.Enums;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class SetInvoiceDataDto
    {
        public bool IsAutoRenew { get; set; }
        public string InvoicePec { get; set; }
        public string SdiCode { get; set; }
        public List<InvoiceDataService> Services { get; set; }
        public List<int> Orders { get; set; }
        public InvoiceCustomerType? CustomerType { get; set; }
    }
}
