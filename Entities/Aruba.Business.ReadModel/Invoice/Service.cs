using Aruba.Business.ReadModel.enums;
using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel.Invoice
{
    public class Service
    {
        public int IDInvoiceData { get; set; }
        public int IDService { get; set; }
        public InvoiceServiceType IDServiceType { get; set; }
        public string ServiceDescription { get; set; }
        public string ClientIP { get; set; }
        public string AppName { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public DateTime? UpdatedOnUtc { get; set; }
        public DateTime? DeletedOnUtc { get; set; }
    }
}