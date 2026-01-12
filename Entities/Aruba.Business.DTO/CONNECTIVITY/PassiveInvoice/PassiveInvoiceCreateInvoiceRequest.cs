using Aruba.Business.DTO.Enums;
using System;

namespace Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice
{
    public class PassiveInvoiceCreateInvoiceRequest
    {
        public PassiveInvoiceProvider ProviderId { get; set; }
        public int TemplateId { get; set; }
        public string Number { get; set; }
        public DateTime Date { get; set; }
        public int CurrencyId { get; set; }
        public decimal TotalNoVat { get; set; }
        public decimal VatPercentage { get; set; }
        public decimal VatValue { get; set; }
        public decimal TotalVat { get; set; }
        public string FileNamePdf { get; set; }
        public string InvoiceFileName { get; set; }
        public byte[] FileContent { get; set; }
        public string OperatorName { get; set; }
    }
}
