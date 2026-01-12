using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class PassiveInvoiceGetInvoice
    {
        public int PassiveInvoiceId { get; set; }
        public int PassiveInvoiceTemplateId { get; set; }
        public int? LastReconciliationExecutionId { get; set; }
        public PassiveInvoiceReconciliationStatus ReconciliationStatusId { get; set; }
        public int? ReconciliationErrorCode { get; set; }
        public string ReconciliationErrorDescription { get; set; }
        public string Number { get; set; }
        public DateTime Date { get; set; }
        public int CurrencyId { get; set; }
        public decimal TotalNoVat { get; set; }
        public decimal VatPercentage { get; set; }
        public decimal VatValue { get; set; }
        public decimal TotalVat { get; set; }
        public string FileNamePdf { get; set; }
        public string FileName { get; set; }
        public PassiveInvoiceProvider PassiveInvoiceProviderId { get; set; }
        public bool HasExclusions { get; set; }
    }
}
